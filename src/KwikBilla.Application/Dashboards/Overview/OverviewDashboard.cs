namespace KwikBilla.Application.Dashboards.Overview
{
    public record OverviewDashboard(
         decimal Collected,
         int PaidCount,
         decimal Outstanding,
         int UnpaidCount,
         decimal Fees,
         decimal MerchantShare,
         IReadOnlyList<OrderStatusSummary> OrderStatuses,
         IReadOnlyList<DailySales> Daily,
         IReadOnlyList<TopItem> TopItems,
         int OtherItemsQuantity);
}