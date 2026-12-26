namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppEntry
    {
        public string Id { get; set; } = string.Empty;
        public List<WhatsAppChange> Changes { get; set; } = [];
    }
}