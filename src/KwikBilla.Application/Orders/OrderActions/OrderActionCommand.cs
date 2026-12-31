using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Orders.OrderActions
{
    public record OrderActionCommand(string From, string OrderId, OrderAction Action);
}