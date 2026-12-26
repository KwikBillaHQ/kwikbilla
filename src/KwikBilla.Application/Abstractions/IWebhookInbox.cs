using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Abstractions
{
    public interface IWebhookInbox
    {
        Task SaveAsync(string payload, WebhookSource source, CancellationToken ct);
    }
}