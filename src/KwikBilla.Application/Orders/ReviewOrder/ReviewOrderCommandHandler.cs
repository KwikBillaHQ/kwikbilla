using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Security;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Orders.ReviewOrder
{
    public class ReviewOrderCommandHandler(IAppDbContext db, ITokenService tokens) 
        : IHandler<ReviewOrderCommand, ApiResponse<string>>
    {
        public async Task<ApiResponse<string>> Handle(ReviewOrderCommand request, CancellationToken ct)
        {
            var exists = await db.Orders
                .AnyAsync(o => o.Id == request.MerchantId && 
                    o.MerchantId == request.MerchantId && 
                    o.Status == OrderStatus.AwaitingConfirmation, ct);

            if (!exists) throw new NotFoundException("Order not found or already handled");

            var token = await tokens.IssueAsync(AccessTokenType.OrderReview, 
                request.OrderId, 
                TimeSpan.FromHours(2),
                false, 
                ct);

            return ApiResponse.Ok(token);
        }
    }
}