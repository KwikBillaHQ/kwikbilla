using KwikBilla.Domain.Common.Enums;
using KwikBilla.Domain.Entities;

namespace KwikBilla.Application.Abstractions
{
    public interface IInboxMessageHandler
    {
        WebhookSource Source { get; }
        Task HandleAsync(InboxMessage message, CancellationToken ct);
    }
}