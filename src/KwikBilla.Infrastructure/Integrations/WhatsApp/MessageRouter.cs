using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Common.Helpers;
using KwikBilla.Application.Common.Response;
using KwikBilla.Application.Conversations;
using KwikBilla.Application.Messaging;
using KwikBilla.Application.Messaging.Incoming;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Application.Orders.ConfirmOrder;
using KwikBilla.Application.Orders.OrderActions;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;

namespace KwikBilla.Infrastructure.Integrations.WhatsApp
{
    internal class MessageRouter(IAppDbContext db, 
        MainMenu mainMenu,
        IIdentityService identityService,
        IEnumerable<IConversationHandler> handlers,
        IWhatsAppClient whatsApp,
        IOptions<AppSettings> options,
        IHandler<ConfirmOrderCommand, ApiResponse<bool>> confirmOrder,
        IHandler<OrderActionCommand, ApiResponse<bool>> orderAction) : IMessageRouter
    {
        private readonly IAppDbContext _db = db;
        private readonly MainMenu _mainMenu = mainMenu;
        private readonly string _clientBaseUrl = options.Value.Admin.ClientBaseUrl;
        private readonly IEnumerable<IConversationHandler> _handlers = handlers;

        public async Task RouteAsync(IncomingMessage message, CancellationToken ct)
        {
            switch (message.Type)
            {
                case IncomingMessageType.Interactive:
                    await Handle(message.From, message.MenuId, ct);
                    break;
                case IncomingMessageType.Document:
                    await Handle(message.From, message.DocumentData?.Id, ct);
                    break;
                case IncomingMessageType.Audio:
                    await Handle(message.From, message?.DocumentData?.Id, message?.DocumentData?.Mime_Type, ct);
                    break;
                case IncomingMessageType.Text:
                    await HandleText(message.From, message.Text, ct);
                    break;
                case IncomingMessageType.Button:
                    await HandleButton(message.From, message.Text, ct);
                    break;
                default:
                    break;
            }
        }

        async Task Handle(string from, string? message, CancellationToken ct)
        {
            #region Local Methods
            async Task DispatchAsync(Conversation c) =>
                await _handlers.Single(h => h.Type == c.Type)
                    .HandleAsync(c.Id, message, ct);

            async Task StartAsync(ConversationType type)
            {
                var c = Conversation.Start(from, type);
                _db.Conversations.Add(c);

                await _db.SaveChangesAsync(ct);
                await DispatchAsync(c);
            }
            #endregion

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(message)) return;

            var active = await _db.Conversations
                   .FirstOrDefaultAsync(c => c.PhoneNumber == from && c.EndedAt == null, ct);

            if (active?.IsExpired ?? false)
            {
                active.End();
                active = null;
            }

            var code = Regex.Match(message, @"\bKB-[A-Z0-9]{6}\b", RegexOptions.IgnoreCase)
                .Value.ToUpperInvariant();

            var seller = await _db.Merchants
                .FirstOrDefaultAsync(m => m.PublicId == code,
                    ct);

            if (seller is not null)
            {
                active?.End();
                await LinkToStore(from, seller.BusinessName!, code, ct);
                return;
            }
            else if (active is not null)
            {
                active.Touch();
                await DispatchAsync(active);
            }
            else if (!await _db.Merchants.AnyAsync(m => m.WhatsAppNumber == from, ct))
                await StartAsync(ConversationType.Onboarding);
            else
            {
                var userName = await identityService.GetUserName(from);

                await _mainMenu.HandleAsync(from, message, userName.CapitalizeEachWord().FirstWord(), ct);
            }
        }

        async Task HandleText(string from, string? message, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(message)) return;

            var confirm = Regex.Match(message, @"^\s*Confirm\s+(ORD-[A-Z0-9]{8})\s*$", RegexOptions.IgnoreCase);
            if (confirm.Success)
            {
                await confirmOrder.Handle(new(from, confirm.Groups[1].Value.ToUpperInvariant()), ct);
                return;
            }

            await Handle(from, message, ct);
        }

        async Task HandleButton(string from, string? payload, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(payload)) return;

            if (OrderCommand.TryParse(payload, out var action, out var orderId))
                await orderAction.Handle(new OrderActionCommand(from, orderId, action), ct);
            else
                await Handle(from, payload, ct);
        }

        async Task Handle(string from, string? mediaId, string? mimeType, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(from) && !string.IsNullOrWhiteSpace(mediaId) && 
                !string.IsNullOrWhiteSpace(mimeType))
            {
                await Task.CompletedTask;
            }
        }

        async Task LinkToStore(string customerPhone, string businessName, string publicId, CancellationToken ct)
        {
            var greeting = $"""
                Hello, and welcome to *{businessName}*! 👋

                Tap below to browse and place your order. After checkout, tap *Confirm on WhatsApp* to send it to us. Once we accept it, we'll send your payment link.
                """;

            await whatsApp.SendAsync(new WhatsAppInteractiveRequest(customerPhone)
                .WithInteraction(greeting)
                .WithCTA($"{_clientBaseUrl}/s/{publicId}", "Visit store"), ct);
        }
    }
}