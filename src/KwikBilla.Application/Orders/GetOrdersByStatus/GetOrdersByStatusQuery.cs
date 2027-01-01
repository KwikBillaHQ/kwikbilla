using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Orders.GetOrdersByStatus
{
    public record GetOrdersByStatusQuery(
        Guid MerchantId,
        int Page,
        OrderStatus Status);
}