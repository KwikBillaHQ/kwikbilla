using KwikBilla.Application.Messaging.Payloads.WhatsApp;
using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Messaging.Incoming
{
    public class IncomingMessage
    {
        public string From { get; init; } = default!;
        public IncomingMessageType Type { get; init; }
        public string? Text { get; set; }
        public string? MenuId { get; set; }
        public WhatsAppDocumentData? DocumentData { get; set; }
    }
}