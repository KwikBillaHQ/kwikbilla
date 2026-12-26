using KwikBilla.Application.Messaging.Payloads.WhatsApp;

namespace KwikBilla.Application.Messaging.Incoming
{
    public class WhatsAppMessage
    {
        public string From { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public WhatsAppText? Text { get; set; }
        public WhatsAppImage? Image { get; set; }
        public WhatsAppAudio? Audio { get; set; }
        public WhatsAppDocument? Document { get; set; }
        public WhatsAppButton? Button { get; set; }
        public WhatsAppInteractive? Interactive { get; set; }
    }
}