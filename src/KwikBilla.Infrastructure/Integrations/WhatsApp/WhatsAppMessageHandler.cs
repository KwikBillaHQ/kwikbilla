using KwikBilla.Application.Abstractions;
using KwikBilla.Application.Messaging.Incoming;
using KwikBilla.Application.Messaging.Payloads.WhatsApp;
using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace KwikBilla.Infrastructure.Integrations.WhatsApp
{
    internal class WhatsAppMessageHandler(IAppDbContext db, 
        IMessageRouter router, 
        IUnitOfWork unitOfWork) : IInboxMessageHandler
    {
        private readonly IAppDbContext _db = db;
        private readonly IMessageRouter _router = router;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public WebhookSource Source => WebhookSource.WhatsApp;

        public async Task HandleAsync(InboxMessage message, CancellationToken ct)
        {
            var payload = JsonSerializer.Deserialize<WhatsAppWebhook>(
                message.Payload,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (!payload!.IsValid()) return;

            var data = payload.GetMessage();
            if (data == null)
            {
                await TryInsertStatusAsync(payload.GetStatus());
                return;
            }

            var processed = await _db.ProcessedEvents
                .AnyAsync(pe => pe.Source == WebhookSource.WhatsApp && pe.ExternalId == data.Id, 
                    ct);

            if (processed) return;

            await using var tx = await _unitOfWork.BeginTransactionAsync(ct);

            _db.ProcessedEvents.Add(ProcessedEvent.Create(data.Id, WebhookSource.WhatsApp));

            var incomingMessage = data.Parse();
            if (incomingMessage == null) return;

            await _router.RouteAsync(incomingMessage, ct);
            await _unitOfWork.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }

        async Task TryInsertStatusAsync(WhatsAppStatus? entity)
        {
            if (entity == null) return;

            var exists = await _db.WhatsAppMessageStatuses
                .AnyAsync(x => x.MessageId == entity.Id && x.Status == entity.Status);

            if (exists) return;

            _db.WhatsAppMessageStatuses.Add(entity.MapToMessage());
            await _db.SaveChangesAsync();
            return;
        }
    }
}
