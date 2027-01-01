using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Orders.FulfillOrder
{
    public class FulfillOrderCommandHandler(IAppDbContext db) : IHandler<FulfillOrderCommand, ApiResponse<bool>>
    {
        public async Task<ApiResponse<bool>> Handle(FulfillOrderCommand request, CancellationToken ct)
        {
            var order = await db.Orders
                .FirstOrDefaultAsync(o => o.Id == request.OrderId && 
                    o.MerchantId == request.MerchantId, 
                 ct) ?? throw new NotFoundException("Order not found");

            order.Fulfil();
            await db.SaveChangesAsync(ct);
            return ApiResponse.Ok(true);
        }
    }
}