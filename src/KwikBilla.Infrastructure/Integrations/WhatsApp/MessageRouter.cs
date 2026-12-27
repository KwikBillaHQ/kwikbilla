using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Conversations;
using KwikBilla.Application.Messaging;
using KwikBilla.Application.Messaging.Incoming;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace KwikBilla.Infrastructure.Integrations.WhatsApp
{
    internal class MessageRouter(IAppDbContext db, 
        MainMenu mainMenu,
        IIdentityService identityService,
        IEnumerable<IConversationHandler> handlers) : IMessageRouter
    {
        private readonly IAppDbContext _db = db;
        private readonly MainMenu _mainMenu = mainMenu;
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
                    await Handle(message.From, message.Text, ct);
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

            if (!string.IsNullOrWhiteSpace(from) && !string.IsNullOrWhiteSpace(message))
            {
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
                    await StartAsync(ConversationType.Order);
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
        }

        async Task Handle(string from, string? mediaId, string? mimeType, CancellationToken ct)
        {
            if (!string.IsNullOrWhiteSpace(from) && !string.IsNullOrWhiteSpace(mediaId) && 
                !string.IsNullOrWhiteSpace(mimeType))
            {
                await Task.CompletedTask;
            }
        }
    }
}