using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Common.Models.Documents;
using KwikBilla.Application.Common.Models.Paystack;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Application.Orders;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace KwikBilla.Infrastructure.BackgroundJobs
{
    public class InvoiceSender(IServiceScopeFactory scopes, ILogger<InvoiceSender> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try { await SendPendingAsync(stoppingToken); }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(ex, "Invoice sending failed");
                }
            }
        }

        async Task SendPendingAsync(CancellationToken ct)
        {
            using var scope = scopes.CreateScope();
            var sp = scope.ServiceProvider;
            var db = sp.GetRequiredService<KwikBillaDbContext>();
            var pdfs = sp.GetRequiredService<IPdfGenerator<InvoicePdf>>();
            var whatsApp = sp.GetRequiredService<IWhatsAppClient>();
            var paystack = sp.GetRequiredService<IPaystackClient>();

            var pending = await db.Invoices
                .Where(i => i.SentAt == null && i.SendAttempts < 5
                    && i.Status == InvoiceStatus.Unpaid
                    && (i.NextSendAt == null || i.NextSendAt <= DateTime.UtcNow))
                .OrderBy(i => i.CreatedAt)
                .Take(10)
                .ToListAsync(ct);

            foreach (var invoice in pending)
            {
                try
                {
                    var merchant = await db.Merchants.Where(m => m.Id == invoice.MerchantId)
                        .Select(m => new { m.BusinessName, m.LogoUrl, m.Settings!.Currency, m.PayoutAccount!.SubaccountCode })
                        .FirstAsync(ct);

                    if (invoice.PaymentUrl is null)
                    {
                        var subaccount = merchant.SubaccountCode
                            ?? throw new ConflictException("Merchant has no subaccount");

                        var result = await paystack.ChargeAsync(PaystackChargeRequest.Create(
                            $"{invoice.CustomerPhone}@customers.kwikbilla.com",
                            invoice.Amount,
                            invoice.PublicId,
                            subaccount), ct);

                        if (!result.Success)
                            throw new ExternalServiceException("Payment initialization failed");

                        invoice.SetPaymentUrl(result.Data!.Data.AuthorizationUrl);
                        await db.SaveChangesAsync(ct);
                    }

                    var accessCode = new Uri(invoice.PaymentUrl!).Segments[^1].TrimEnd('/');

                    var order = await db.Orders.Include(o => o.Items)
                        .FirstOrDefaultAsync(o => o.Id == invoice.OrderId, ct);

                    var lines = order?.Items
                        .Select(i => new ReviewLine(i.Name, i.Quantity, i.UnitPrice))
                        .ToList() ?? [];

                    byte[]? logo = null;
                    if (merchant.LogoUrl is not null)
                    {
                        try
                        {
                            var http = sp.GetRequiredService<IHttpClientFactory>().CreateClient();
                            logo = await http.GetByteArrayAsync(merchant.LogoUrl, ct);
                        }
                        catch (HttpRequestException ex)
                        {
                            logger.LogWarning(ex, "Logo could not be loaded");
                        }
                    }

                    var pdf = pdfs.Generate(new(invoice.PublicId,
                        merchant.BusinessName!,
                        invoice.CustomerName,
                        merchant.Currency.GetDescription(),
                        invoice.CreatedAt,
                        lines,
                        order?.DeliveryFee ?? 0,
                        invoice.Amount));

                    var fileName = $"{invoice.PublicId}.pdf";
                    var mediaId = await whatsApp.UploadFileAsync(pdf, fileName, ct);

                    var sent = await whatsApp.SendAsync(
                        new WhatsAppTemplateRequest(invoice.CustomerPhone, WhatsAppTemplates.PaymentRequest)
                            .WithDocument(mediaId, fileName)
                            .WithBody(invoice.CustomerName, 
                                invoice.PublicId,
                                merchant.BusinessName!, 
                                merchant.Currency.GetDescription(),
                                invoice.Amount.ToString("N2", CultureInfo.InvariantCulture))
                            .WithCTAButton(accessCode), ct);

                    if (sent) invoice.MarkSent();
                    else invoice.RecordSendFailure();
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    invoice.RecordSendFailure();
                    logger.LogError(ex, "Invoice {Id} not sent", invoice.PublicId);
                }

                await db.SaveChangesAsync(ct);
            }
        }
    }
}