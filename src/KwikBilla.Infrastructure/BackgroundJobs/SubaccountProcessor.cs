using KwikBilla.Application.Abstractions;
using KwikBilla.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KwikBilla.Infrastructure.BackgroundJobs
{
    public class SubaccountProcessor(IServiceScopeFactory scopes, ILogger<SubaccountProcessor> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));
            while (await timer.WaitForNextTickAsync(ct))
            {
                try { await ProcessAsync(ct); }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    logger.LogError(ex, "Subaccount processing failed");
                }
            }
        }

        private async Task ProcessAsync(CancellationToken ct)
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<KwikBillaDbContext>();
            var paystack = scope.ServiceProvider.GetRequiredService<IPaystackClient>();

            var pending = await db.PayoutAccounts
                .Where(a => a.SubaccountCode == null && a.SubaccountAttempts < 5
                    && (a.NextSubaccountAttemptAt == null
                        || a.NextSubaccountAttemptAt <= DateTime.UtcNow))
                .Take(10)
                .ToListAsync(ct);

            foreach (var account in pending)
            {
                try
                {
                    var name = await db.Merchants.Where(m => m.Id == account.MerchantId)
                        .Select(m => m.BusinessName).FirstAsync(ct);

                    var subAccount = await paystack
                        .CreateSubaccountAsync(name!, 
                            account.BankCode,
                            account.AccountNumber, ct);

                    if (subAccount is { Success: true, Data: not null })
                    {
                        account.SetSubAccount(subAccount.Data.SubaccountCode);
                        account.SetBankName(subAccount.Data.SettlementBank);
                    }
                }
                catch (Exception ex) when (!ct.IsCancellationRequested)
                {
                    account.RecordSubaccountFailure();
                    logger.LogError(ex, "Subaccount failed for account {Id}", account.Id);
                }
                await db.SaveChangesAsync(ct);
            }
        }
    }
}
