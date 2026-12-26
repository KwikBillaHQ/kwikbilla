using KwikBilla.Domain.Common;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Domain.Entities
{
    public class InboxMessage : BaseEntity
    {
        public WebhookSource Source { get; private set; }
        public string Payload { get; private set; } = default!;
        public DateTime? ProcessedAt { get; private set; }
        public int Attempts { get; private set; }
        public string? Error { get; private set; }

        private InboxMessage() { }

        public static InboxMessage Create(string payload, WebhookSource source)
        {
            return new InboxMessage
            {
                Payload = payload,
                Source = source,
            };
        }

        public void MarkProcessed() 
        { 
            ProcessedAt = DateTime.UtcNow; 
            Error = null; 
        }

        public void MarkFailed(string error) 
        { 
            Attempts++; 
            Error = error; 
        }
    }
}