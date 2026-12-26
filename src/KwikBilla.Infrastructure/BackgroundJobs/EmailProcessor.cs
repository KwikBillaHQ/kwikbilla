using KwikBilla.Infrastructure.Notifications.Email.Interfaces;
using KwikBilla.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KwikBilla.Infrastructure.BackgroundJobs
{
    public class EmailProcessor(IServiceScopeFactory scopes, ILogger<EmailProcessor> logger) 
        : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(3));
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try { await SendPendingAsync(stoppingToken); }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    logger.LogError(ex, "Email processing failed");
                }
            }
        }

        private async Task SendPendingAsync(CancellationToken ct)
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KwikBillaDbContext>();
            var resend = scope.ServiceProvider.GetRequiredService<IResendClient>();

            var pending = await db.EmailMessages
                .Include(e => e.Attachments)
                .Where(e => e.SentAt == null && e.Attempts < 5
                            && e.NextAttemptAt <= DateTime.UtcNow)
                .OrderBy(e => e.CreatedAt)
                .Take(20)
                .ToListAsync(ct);

            foreach (var email in pending)
            {
                try
                {
                    await resend.SendAsync(email, ct);

                    email.MarkSent();
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    email.Attempt();
                    email.SetNextAttempt(DateTime.UtcNow.AddSeconds(30 * email.Attempts));
                    logger.LogError(ex, "Email {Id} failed", email.Id);
                }
                await db.SaveChangesAsync(ct);
            }
        }
    }
}