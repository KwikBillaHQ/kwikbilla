using KwikBilla.Application.Abstractions;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using KwikBilla.Infrastructure.Persistence;

namespace KwikBilla.Infrastructure.Integrations.WhatsApp
{
    internal class WebhookInbox(KwikBillaDbContext db) : IWebhookInbox
    {
        private readonly KwikBillaDbContext _db = db;

        public async Task SaveAsync(string payload, WebhookSource source, CancellationToken ct)
        {
            var data = InboxMessage.Create(payload, source);
            _db.InboxMessages.Add(data);    
            await _db.SaveChangesAsync(ct);
        }
    }
}