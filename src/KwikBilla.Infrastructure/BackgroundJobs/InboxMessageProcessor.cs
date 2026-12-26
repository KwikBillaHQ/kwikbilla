using KwikBilla.Application.Abstractions;
using KwikBilla.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KwikBilla.Infrastructure.BackgroundJobs
{
    public class InboxMessageProcessor(IServiceScopeFactory scopes, 
        ILogger<InboxMessageProcessor> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try { await ProcessBatchAsync(stoppingToken); }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(ex, "Inbox processing failed");
                }
            }
        }

        private async Task ProcessBatchAsync(CancellationToken ct)
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KwikBillaDbContext>();

            var pending = await db.InboxMessages
                .Where(x => x.ProcessedAt == null && 
                    x.Attempts < 5)
                .OrderBy(x => x.CreatedAt)
                .Take(20)
                .ToListAsync(ct);

            foreach (var row in pending)
            {
                try
                {
                    using var rowScope = scopes.CreateScope();
                    var handler = rowScope.ServiceProvider
                        .GetRequiredKeyedService<IInboxMessageHandler>(row.Source);

                    await handler.HandleAsync(row, ct);
                    row.MarkProcessed();
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    logger.LogError(ex, "Inbox row {Id} failed", row.Id);
                    row.MarkFailed(ex.Message);
                }

                await db.SaveChangesAsync(ct);
            }
        }
    }
}