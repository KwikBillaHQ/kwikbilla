using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Conversations;
using KwikBilla.Application.Messaging.Outgoing.WhatsApp;
using KwikBilla.Application.Security;
using KwikBilla.Application.Settings;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Common.Extensions;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace KwikBilla.Application.Messaging
{
    public class MainMenu(IAppDbContext db, 
        IWhatsAppClient whatsApp,
        ITokenService tokens,
        IOptions<AppSettings> options,
        IEnumerable<IConversationHandler> handlers)
    {
        private readonly string _clientBaseUrl = options.Value.Admin.ClientBaseUrl;
        private readonly IEnumerable<IConversationHandler> _handlers = handlers;

        public async Task HandleAsync(string from, string message, string? name, CancellationToken ct)
        {
            switch (message.FromDescription<MainMenuItems>())
            {
                case MainMenuItems.CreateInvoice:
                    await StartAsync(from, message, ConversationType.Invoice, ct);
                    break;
                case MainMenuItems.ManageItems:
                    await ManageItems(from, ct);
                    break;
                default:
                    await whatsApp.SendAsync(OutgoingRequestExtensions.GetMenuOptionPayload(from, name), 
                            ct);
                    break;
            }
        }

        async Task StartAsync(string from, string message, ConversationType type, CancellationToken ct)
        {
            var conversation = Conversation.Start(from, type);
            db.Conversations.Add(conversation);
            await db.SaveChangesAsync(ct);

            await _handlers.Single(h => h.Type == type)
                .HandleAsync(conversation.Id, message, ct);
        }

        async Task ManageItems(string from, CancellationToken ct)
        {
            var merchantId = await db.Merchants
                .Where(m => m.WhatsAppNumber == from)
                .Select(m => m.Id)
                .FirstAsync(ct);

            var token = await tokens
                .IssueAsync(AccessTokenType.Catalogue, 
                    merchantId, 
                    TimeSpan.FromHours(1), 
                    false, 
                    ct);

            await whatsApp.SendAsync(new WhatsAppInteractiveRequest(from)
                .WithInteraction("Add or update what you sell.")
                .WithCTA($"{_clientBaseUrl}/catalogue#token={token}", "Open my items"), ct);
        }
    }
}