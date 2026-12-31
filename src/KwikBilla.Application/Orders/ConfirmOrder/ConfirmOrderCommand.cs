namespace KwikBilla.Application.Orders.ConfirmOrder
{
    public record ConfirmOrderCommand(string From, string OrderId);
}