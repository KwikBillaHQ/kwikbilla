using KwikBilla.Domain.Common;

namespace KwikBilla.Domain.Entities
{
    public class WhatsAppMessageStatus : BaseEntity
    {
        public string MessageId { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime Timestamp { get; set; }
        public string RecipientId { get; set; } = null!;
        public string? ErrorTitle { get; set; }
        public string? ErrorMessage { get; set; }
        public string? ErrorDetails { get; set; }
        public string? Href { get; set; }
    }
}
