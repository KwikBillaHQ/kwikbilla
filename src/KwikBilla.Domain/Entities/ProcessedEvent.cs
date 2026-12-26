using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Domain.Entities
{
    public class ProcessedEvent : BaseEntity
    {
        public string ExternalId { get; private set; } = default!;
        public WebhookSource Source { get; private set; }

        public static ProcessedEvent Create(string externalId, WebhookSource source) => new()
        {
            ExternalId = externalId,
            Source = source,
        };
    }
}