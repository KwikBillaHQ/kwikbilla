using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.BackgroundJobs.Helpers;
using KwikBilla.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KwikBilla.Infrastructure.BackgroundJobs
{
    public class InvoiceDeliveryProcessor(IServiceScopeFactory scopes, ILogger<InvoiceDeliveryProcessor> logger) 
        : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(10));
            do
            {
                try
                {
                    await SendPendingAsync(stoppingToken);
                    await SendReceiptsAsync(stoppingToken);
                    await NotifyMerchantsAsync(stoppingToken);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(ex, "Invoice delivery cycle failed");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private Task SendPendingAsync(CancellationToken ct) => ProcessAsync(
            q => q.Where(i => i.Status == InvoiceStatus.Unpaid
                && i.SentAt == null && i.SendAttempts < 5
                && (i.NextSendAt == null || i.NextSendAt <= DateTime.UtcNow)),
            async (sp, invoice) =>
            {
                if (await sp.GetRequiredService<InvoiceSender>().SendInvoiceAsync(invoice, ct))
                    invoice.MarkSent();
                else
                    invoice.RecordSendFailure();
            },
            invoice => invoice.RecordSendFailure(), ct);

        private Task SendReceiptsAsync(CancellationToken ct) => ProcessAsync(
            q => q.Where(i => i.Status == InvoiceStatus.Paid
                && i.ReceiptSentAt == null && i.ReceiptSentAttempts < 5
                && (i.NextReceiptSentAt == null || i.NextReceiptSentAt <= DateTime.UtcNow)),
            async (sp, invoice) =>
            {
                if (await sp.GetRequiredService<InvoiceSender>().SendReceiptAsync(invoice, ct))
                    invoice.MarkReceiptSent();
                else
                    invoice.RecordReceiptSendFailure();
            },
            invoice => invoice.RecordReceiptSendFailure(), ct);

        private Task NotifyMerchantsAsync(CancellationToken ct) => ProcessAsync(
            q => q.Where(i => i.Status == InvoiceStatus.Paid
                && i.MerchantNotifiedAt == null && i.MerchantNotifyAttempts < 5
                && (i.NextMerchantNotifyAt == null || i.NextMerchantNotifyAt <= DateTime.UtcNow)),
            async (sp, invoice) =>
            {
                if (await sp.GetRequiredService<InvoiceSender>().NotifyMerchantAsync(invoice, ct))
                    invoice.MarkMerchantNotified();
                else
                    invoice.RecordMerchantNotifyFailure();
            },
            invoice => invoice.RecordMerchantNotifyFailure(), ct);

        private async Task ProcessAsync(
            Func<IQueryable<Invoice>, IQueryable<Invoice>> filter,
            Func<IServiceProvider, Invoice, Task> handle,
            Action<Invoice> onError,
            CancellationToken ct)
        {
            List<Guid> ids;
            using (var scope = scopes.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<KwikBillaDbContext>();
                ids = await filter(db.Invoices)
                    .OrderBy(i => i.CreatedAt)
                    .Select(i => i.Id).Take(10)
                    .ToListAsync(ct);
            }

            foreach (var id in ids)
            {
                try
                {
                    using var scope = scopes.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<KwikBillaDbContext>();
                    var invoice = await db.Invoices.FirstAsync(i => i.Id == id, ct);

                    await handle(scope.ServiceProvider, invoice);
                    await db.SaveChangesAsync(ct);
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    logger.LogError(ex, "Delivery failed for invoice {Id}", id);

                    using var scope = scopes.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<KwikBillaDbContext>();
                    var invoice = await db.Invoices.FirstAsync(i => i.Id == id, ct);
                    onError(invoice);
                    await db.SaveChangesAsync(ct);
                }
            }
        }

    }
}