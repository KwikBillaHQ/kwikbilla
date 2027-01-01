using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Dashboards.Overview.GetDashboardOverview
{
    public class GetDashboardOverviewQueryHandler(IAppDbContext db) : IHandler<GetDashboardOverviewQuery, ApiResponse<OverviewDashboard>>
    {
        public async Task<ApiResponse<OverviewDashboard>> Handle(GetDashboardOverviewQuery request, CancellationToken ct)
        {
            var days = Math.Clamp(request.Days, 1, 90);
            var offset = TimeSpan.FromHours(1);
            var today = DateTime.UtcNow.Add(offset).Date;
            var from = DateTime.SpecifyKind(today.AddDays(1 - days) - offset, DateTimeKind.Utc);

            var invoices = db.Invoices
                .AsNoTracking()
                .Where(i => i.MerchantId == request.MerchantId);

            var paid = invoices.Where(i => i.Status == InvoiceStatus.Paid && i.PaidAt >= from);
            var unpaid = invoices.Where(i => i.Status == InvoiceStatus.Unpaid);
            var payments = await paid.Select(i => new { i.PaidAt, i.Amount }).ToListAsync(ct);

            var byDay = payments
                .GroupBy(p => p.PaidAt!.Value.Add(offset).Date)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

            var topItems = await db.Orders
                .Where(o => paid.Any(i => i.OrderId == o.Id))
                .SelectMany(o => o.Items)
                .GroupBy(i => i.Name)
                .Select(g => new { Name = g.Key, Quantity = g.Sum(i => i.Quantity) })
                .OrderByDescending(x => x.Quantity)
                .ToListAsync(ct);

            var top = topItems.Take(5).ToList();

            var settlements = await db.Orders.AsNoTracking()
                .Where(o => paid.Any(i => i.OrderId == o.Id))
                .Select(o => new { o.ProviderFee, o.MerchantShare })
                .ToListAsync(ct);

            var statusRows = await invoices
                .Where(i => i.CreatedAt >= from)
                .Join(db.Orders, i => i.OrderId, o => o.Id, (i, o) => new { o.Status, i.Amount })
                .ToListAsync(ct);

            return ApiResponse.Ok(new OverviewDashboard(payments.Sum(p => p.Amount),
                payments.Count,
                await unpaid.SumAsync(i => i.Amount, ct),
                await unpaid.CountAsync(ct),
                settlements.Sum(o => o.ProviderFee ?? 0),
                settlements.Sum(o => o.MerchantShare ?? 0),
                [.. statusRows
                    .GroupBy(r => r.Status)
                    .Select(g => new OrderStatusSummary(g.Key.ToString(), g.Count(), g.Sum(r => r.Amount)))],
                [.. Enumerable.Range(0, days)
                    .Select(n => today.AddDays(n + 1 - days))
                    .Select(d => new DailySales(d.ToString("yyyy-MM-dd"), byDay.GetValueOrDefault(d)))],
                [.. top.Select(t => new TopItem(t.Name, t.Quantity))],
                topItems.Skip(5).Sum(i => i.Quantity)
            ));
        }
    }
}