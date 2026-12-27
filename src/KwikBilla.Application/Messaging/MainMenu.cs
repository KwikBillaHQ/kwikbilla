using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Conversations;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;

namespace KwikBilla.Application.Messaging
{
    public class MainMenu(IAppDbContext db, 
        IWhatsAppClient whatsApp, 
        IEnumerable<IConversationHandler> handlers)
    {
        private readonly IAppDbContext _db = db;
        private readonly IWhatsAppClient _whatsApp = whatsApp;
        private readonly IEnumerable<IConversationHandler> _handlers = handlers;

        public async Task HandleAsync(string from, string message, string? name, CancellationToken ct)
        {
            switch (message.FromDescription<MainMenuItems>())
            {
                case MainMenuItems.CreateInvoice:
                    await StartAsync(from, message, ConversationType.Invoice, ct);
                    break;
                default:
                    await _whatsApp.SendAsync(OutgoingRequestExtensions.GetMenuOptionPayload(from, name), 
                            ct);
                    break;
            }
        }

        async Task StartAsync(string from, string message, ConversationType type, CancellationToken ct)
        {
            var conversation = Conversation.Start(from, type);
            _db.Conversations.Add(conversation);
            await _db.SaveChangesAsync(ct);

            await _handlers.Single(h => h.Type == type)
                .HandleAsync(conversation.Id, message, ct);
        }
    }
}