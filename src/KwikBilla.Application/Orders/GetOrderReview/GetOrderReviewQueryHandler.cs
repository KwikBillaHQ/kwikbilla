using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Extensions;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Orders.GetOrderReview
{
    public class GetOrderReviewHandler(IAppDbContext db) : IHandler<GetOrderReviewQuery, ApiResponse<OrderReviewDto>>
    {
        public async Task<ApiResponse<OrderReviewDto>> Handle(GetOrderReviewQuery q, CancellationToken ct)
        {
            var o = await db.Orders
                .AsNoTracking()
                .Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == q.OrderId, 
                    ct) ?? throw new NotFoundException("Order not found");

            var currency = await db.Merchants.Where(m => m.Id == o.MerchantId)
                .Select(m => m.Settings!.Currency).FirstAsync(ct);

            return ApiResponse.Ok(new OrderReviewDto(o.PublicId, 
                o.CustomerName, 
                o.Note,
                o.Status.ToString(), 
                currency.GetDescription(), 
                o.Total,
                o.Items.Select(i => new ReviewLine(i.Name, i.Quantity, i.UnitPrice)).ToList()));
        }
    }
}