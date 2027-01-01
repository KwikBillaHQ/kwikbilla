using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Orders.GetOrdersByStatus
{
    public class GetOrdersByStatusQueryHandler(IAppDbContext db) : IHandler<GetOrdersByStatusQuery, PagedResult<OrderDto>>
    {
        public async Task<PagedResult<OrderDto>> Handle(GetOrdersByStatusQuery request, CancellationToken ct)
        {
            const int size = 20;
            var page = Math.Clamp(request.Page, 1, 1000);

            var orders = await db.Orders
                .AsNoTracking()
                .Where(o => o.MerchantId == request.MerchantId &&
                    o.Status == request.Status)
                .OrderByDescending(o => o.CreatedAt)
                .Skip((page - 1) * size)
                .Take(size + 1)
                .Select(o => new OrderDto(
                    o.Id,
                    o.PublicId,
                    o.CustomerName,
                    o.CustomerPhone,
                    o.Note,
                    o.CreatedAt,
                    o.Items.Sum(i => i.UnitPrice * i.Quantity) + o.DeliveryFee,
                    o.Items.Select(i => new OrderItemDto(i.Name, i.Quantity))
                        .ToList()))
                .ToListAsync(ct);

            return new([.. orders.Take(size)], page, orders.Count > size);
        }
    }
}