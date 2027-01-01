namespace KwikBilla.Application.Orders.ReviewOrder
{
    public record ReviewOrderCommand(Guid OrderId, Guid MerchantId);
}