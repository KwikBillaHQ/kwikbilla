namespace KwikBilla.Application.Orders.FulfillOrder
{
    public record FulfillOrderCommand(Guid OrderId, Guid MerchantId);
}