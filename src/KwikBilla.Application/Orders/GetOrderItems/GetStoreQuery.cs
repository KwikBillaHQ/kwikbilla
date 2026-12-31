namespace KwikBilla.Application.Orders.GetOrderItems
{
    public record GetStoreQuery(string StoreId, int Page, string? Search);
}