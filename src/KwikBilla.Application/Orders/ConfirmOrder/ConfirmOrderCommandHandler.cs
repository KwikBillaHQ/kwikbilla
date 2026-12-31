using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace KwikBilla.Application.Orders.ConfirmOrder
{
    public class ConfirmOrderCommandHandler(IAppDbContext db, IWhatsAppClient whatsApp,
    IIdentityService identity) : IHandler<ConfirmOrderCommand, ApiResponse<bool>>
    {
        public async Task<ApiResponse<bool>> Handle(ConfirmOrderCommand c, CancellationToken ct)
        {
            var order = await db.Orders.Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.PublicId == c.OrderId, ct);

            if (order is null || order.Status != OrderStatus.AwaitingConfirmation)
            {
                await whatsApp.SendAsync(new WhatsAppInteractiveRequest(c.From)
                    .WithText("That order can't be confirmed. It may have expired."), ct);
                return ApiResponse.Ok(false);
            }

            order.Confirm(c.From);
            await db.SaveChangesAsync(ct);

            var merchant = await db.Merchants.Where(m => m.Id == order.MerchantId)
                .Select(m => new { m.WhatsAppNumber, m.BusinessName, m.Settings!.Currency })
                .FirstAsync(ct);
            var name = await identity.GetUserName(merchant.WhatsAppNumber);

            await whatsApp.SendAsync(new WhatsAppInteractiveRequest(c.From)
                .WithText($"Thanks! *{merchant.BusinessName!.CapitalizeEachWord()}* has your order {order.PublicId}. " + 
                   "We'll send your payment link once it's accepted."), ct);

            await whatsApp.SendAsync(
                new WhatsAppTemplateRequest(merchant.WhatsAppNumber, "order_request")
                    .WithBody(name.CapitalizeEachWord().FirstWord(), order.PublicId,
                        order.CustomerName, merchant.Currency.GetDescription(),
                        order.Total.ToString("N2", CultureInfo.InvariantCulture))
                    .WithQuickReply(OrderCommand.Build(OrderAction.View, order.PublicId))
                    .WithQuickReply(OrderCommand.Build(OrderAction.Reject, order.PublicId)), ct);

            return ApiResponse.Ok(true);
        }
    }
}