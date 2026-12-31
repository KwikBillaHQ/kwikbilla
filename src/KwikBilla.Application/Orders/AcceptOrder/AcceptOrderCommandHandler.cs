using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace KwikBilla.Application.Orders.AcceptOrder
{
    public class AcceptOrderCommandHandler(IAppDbContext db): IHandler<AcceptOrderCommand, ApiResponse<bool>>
    {
        public async Task<ApiResponse<bool>> Handle(AcceptOrderCommand c, CancellationToken ct)
        {
            var order = await db.Orders.Include(x => x.Items)
                .FirstOrDefaultAsync(x => x.Id == c.OrderId, ct)
            ?? throw new NotFoundException("Order not found");

            var merchant = await db.Merchants.Where(m => m.Id == order.MerchantId)
                .Select(m => new {
                    m.BusinessName,
                    m.Settings!.Currency,
                    CanBePaid = m.PayoutAccount!.SubaccountCode != null
                })
                .FirstAsync(ct);

            if (!merchant.CanBePaid)
                throw new ConflictException("Your payout account isn't ready yet. Try again shortly.");

            order.Accept(c.DeliveryFee);

            var invoice = Invoice.Create(order.MerchantId, 
                order.Id,
                order.CustomerPhone!, 
                order.CustomerName, 
                order.Total);

            db.Invoices.Add(invoice);

            var tokens = await db.AccessTokens.Where(t => t.ReferenceId == order.Id
                && t.Type == AccessTokenType.OrderReview && t.UsedAt == null).ToListAsync(ct);
            tokens.ForEach(t => t.MarkUsed());

            await db.SaveChangesAsync(ct);
            return ApiResponse.Ok(true);
        }
    }
}