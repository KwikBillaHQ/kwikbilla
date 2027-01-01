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
                case MainMenuItems.ManageStore:
                    await MyStore(from, ct);
                    break;
                default:
                    await whatsApp.SendAsync(OutgoingRequestExtensions
                        .GetMenuOptionPayload(from, name), 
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
                    TimeSpan.FromHours(2), 
                    false, 
                    ct);

            await whatsApp.SendAsync(new WhatsAppInteractiveRequest(from)
                .WithInteraction("Add or update what you sell.")
                .WithCTA($"{_clientBaseUrl}/catalogue#token={token}", "Open my items"), ct);
        }

        async Task MyStore(string from, CancellationToken ct)
        {
            var merchant = await db.Merchants
                .Where(m => m.WhatsAppNumber == from)
                .Select(m => new { m.Id, m.BusinessName })
                .FirstAsync(ct);

            var token = await tokens
                .IssueAsync(AccessTokenType.Store,
                    merchant.Id,
                    TimeSpan.FromHours(2),
                    false,
                    ct);

            var message = $"""
                *{merchant.BusinessName}* 🏪

                Check your orders, update your items, and get your store link and QR code to share with customers.

                🔒 The button below is just for you. Please don't forward it. It expires in 2 hours.
                """;

            await whatsApp.SendAsync(new WhatsAppInteractiveRequest(from)
                .WithInteraction(message)
                .WithCTA($"{_clientBaseUrl}/my-store#token={token}", "Manage Store"), ct);
        }
    }
}