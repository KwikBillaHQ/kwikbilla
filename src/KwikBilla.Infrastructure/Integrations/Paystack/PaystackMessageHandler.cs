using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Models.Paystack;
using KwikBilla.Application.Messaging.Payloads.Paystack;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace KwikBilla.Infrastructure.Integrations.Paystack
{
    internal class PaystackMessageHandler(IAppDbContext db, 
        IUnitOfWork unitOfWork, 
        ILogger<PaystackMessageHandler> logger) : IInboxMessageHandler
    {
        public WebhookSource Source => WebhookSource.Paystack;

        public async Task HandleAsync(InboxMessage message, CancellationToken ct)
        {
            var payload = JsonSerializer.Deserialize<PaystackWebhookDto>(
                message.Payload,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (!payload!.IsValid()) return;

            var externalId = $"{payload.Event}:{payload.Data.Id}:{payload.Data.Reference}";
            var processed = await db.ProcessedEvents
                .AnyAsync(pe => pe.Source == WebhookSource.Paystack && pe.ExternalId == externalId,
                    ct);

            if (processed) return;

            await using var tx = await unitOfWork.BeginTransactionAsync(ct);

            db.ProcessedEvents.Add(ProcessedEvent.Create(externalId, WebhookSource.Paystack));
            if(GetEventHandlers().TryGetValue(payload.Event, out var handler))
            {
                await handler(payload, ct);
            }

            await tx.CommitAsync(ct);
        }

        #region Handlers
        async Task HandleChargeSuccess(PaystackWebhookDto data, CancellationToken ct)
        {
            var prefix = data.Data.Reference.Split("-")[0];
            switch(prefix)
            {
                case "INV":
                    await InvoiceChargeSuccess(data.Data, ct);
                    break;
                default:
                    break;
            }
        }

        async Task HandleChargeFailure(PaystackWebhookDto data, CancellationToken ct)
        {
            await Task.CompletedTask;
        }

        #endregion

        async Task InvoiceChargeSuccess(PaystackData data, CancellationToken ct)
        {
            var invoice = await db.Invoices
                .FirstOrDefaultAsync(i => i.PublicId == data.Reference, ct);

            if (invoice is null || invoice.Status == InvoiceStatus.Paid) return;

            var merchant = await db.Merchants.Where(m => m.Id == invoice.MerchantId)
                .Select(m => new { m.UserId, m.WhatsAppNumber, m.BusinessName, m.Settings!.Currency })
                .FirstAsync(ct);

            if (data.Amount != (long)Math.Round(invoice.Amount * 100) || data.Currency != merchant.Currency.GetDescription())
            {
                logger.LogError("Payment mismatch for {Reference}: {Kobo} {Currency}",
                    data.Reference, data.Amount, data.Currency);
                return;
            }

            invoice.MarkPaid();
            var order = await db.Orders.FirstAsync(o => o.Id == invoice.OrderId, ct);
            order.MarkPaid();
            if (data.Fees is long fee && data.FeesSplit is not null)
                order.SetSettlement(fee, data.FeesSplit.Subaccount);

            await db.SaveChangesAsync(ct);
        }

        Dictionary<string, Func<PaystackWebhookDto, CancellationToken, Task>> GetEventHandlers() =>
            new()
            {
                [PaystackEvents.ChargeSuccess] = HandleChargeSuccess,
                [PaystackEvents.ChargeFailed] = HandleChargeFailure
            };
    }
}