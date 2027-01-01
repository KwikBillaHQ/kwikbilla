using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Globalization;

namespace KwikBilla.Infrastructure.BackgroundJobs.Helpers
{
    internal class InvoiceSender(IAppDbContext db,
        PaymentLinkService paymentLinks,
        InvoiceDocumentBuilder documents,
        IWhatsAppClient whatsApp,
        IOptions<AppSettings> options)
    {
        public async Task<bool> SendInvoiceAsync(Invoice invoice, CancellationToken ct)
        {
            var paymentUrl = await paymentLinks.GetOrCreateAsync(invoice, ct);
            var doc = await documents.BuildAsync(invoice, verifyUrl: null, ct);
            var accessCode = new Uri(paymentUrl).Segments[^1].TrimEnd('/');
            var fileName = $"{invoice.PublicId}_paid.pdf";
            var mediaId = await whatsApp.UploadFileAsync(doc.Pdf, fileName, ct);
            return await whatsApp.SendAsync(
                   new WhatsAppTemplateRequest(invoice.CustomerPhone, WhatsAppTemplates.PaymentRequest)
                       .WithDocument(mediaId, fileName)
                       .WithBody(invoice.CustomerName,
                           invoice.PublicId,
                           doc.BusinessName,
                           doc.Currency,
                           invoice.Amount.ToString("N2", CultureInfo.InvariantCulture))
                       .WithCTAButton(accessCode), ct);
        }

        public async Task<bool> SendReceiptAsync(Invoice invoice, CancellationToken ct)
        {
            var verifyUrl = $"{options.Value.Admin.ClientBaseUrl}/r/{invoice.PublicId}";
            var doc = await documents.BuildAsync(invoice, verifyUrl, ct);

            var fileName = $"{invoice.PublicId}_paid.pdf";
            var mediaId = await whatsApp.UploadFileAsync(doc.Pdf, fileName, ct);
            return await whatsApp.SendAsync(
                   new WhatsAppTemplateRequest(invoice.CustomerPhone, WhatsAppTemplates.PaymentReceipt)
                       .WithDocument(mediaId, fileName)
                       .WithBody(invoice.CustomerName.FirstWord(),
                           doc.BusinessName,
                           doc.Currency,
                           invoice.Amount.ToString("N2", CultureInfo.InvariantCulture),
                           invoice.PublicId)
                       .WithCTAButton(invoice.PublicId), ct);
        }

        public async Task<bool> NotifyMerchantAsync(Invoice invoice, CancellationToken ct)
        {
            var merchant = await db.Merchants.Where(m => m.Id == invoice.MerchantId)
                .Select(m => new { m.Settings!.Currency, m.WhatsAppNumber })
                .FirstAsync(ct);

            var orderId = await db.Orders.Where(o => o.Id == invoice.OrderId)
                .Select(o => o.PublicId)
                .FirstOrDefaultAsync(ct);

            var subject = orderId is null ? $"invoice {invoice.PublicId}" : $"order {orderId}";
            return await whatsApp.SendAsync(
                new WhatsAppTemplateRequest(merchant.WhatsAppNumber, WhatsAppTemplates.PaymentAlert)
                    .WithBody(invoice.CustomerName,
                        merchant.Currency.GetDescription(),
                        $"{invoice.Amount:N2}",
                        subject), ct);
        }
    }
}