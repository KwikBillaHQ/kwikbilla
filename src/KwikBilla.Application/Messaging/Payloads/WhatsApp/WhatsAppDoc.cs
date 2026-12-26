namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public abstract class WhatsAppDoc
    {
        public string Id { get; set; } = string.Empty;
        public string Mime_Type { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}