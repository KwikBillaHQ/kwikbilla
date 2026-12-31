using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Application.Security;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KwikBilla.Application.Orders.OrderActions
{
    public class OrderActionCommandHandler(IAppDbContext db, 
            ITokenService tokens, 
            IWhatsAppClient whatsApp, 
            IOptions<AppSettings> options) 
        : IHandler<OrderActionCommand, ApiResponse<bool>>
    {
        private readonly string _clientBaseUrl = options.Value.Admin.ClientBaseUrl;

        public async Task<ApiResponse<bool>> Handle(OrderActionCommand command, CancellationToken ct)
        {
            var order = await db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.PublicId == command.OrderId && 
                    db.Merchants.Any(m => m.Id == o.MerchantId && m.WhatsAppNumber == command.From), 
                        ct);

            if (order is null) return ApiResponse.Ok(false);

            if (order.Status != OrderStatus.Pending)
            {
                await SendTextAsync(command.From, $"Order {order.PublicId} has already been handled.", ct);
                return ApiResponse.Ok(false);
            }

            switch (command.Action)
            {
                case OrderAction.View:
                    await ViewAsync(order, command.From, ct);
                    break;
                case OrderAction.Reject:
                    await RejectAsync(order, order.CustomerPhone, ct);
                    break;
            }

            return ApiResponse.Ok(true);
        }

        private async Task ViewAsync(Order order, string merchantPhone, CancellationToken ct)
        {
            var token = await tokens.IssueAsync(AccessTokenType.OrderReview, 
                order.Id, 
                TimeSpan.FromMinutes(30), 
                false, ct);

            await whatsApp.SendAsync(new WhatsAppInteractiveRequest(merchantPhone)
                .WithInteraction($"Review order {order.PublicId}.")
                .WithCTA($"{_clientBaseUrl}/review-order#token={token}", "Review order"), ct);
        }

        private async Task RejectAsync(Order order, string merchantPhone, CancellationToken ct)
        {
            order.Reject();
            await db.SaveChangesAsync(ct);

            await SendTextAsync(order.CustomerPhone, $"Sorry, your order {order.PublicId} couldn't be accepted.", ct);
            await SendTextAsync(merchantPhone, $"Order {order.PublicId} rejected.", ct);
        }

        private Task SendTextAsync(string to, string text, CancellationToken ct) =>
            whatsApp.SendAsync(new WhatsAppInteractiveRequest(to).WithText(text), ct);
    }
}
