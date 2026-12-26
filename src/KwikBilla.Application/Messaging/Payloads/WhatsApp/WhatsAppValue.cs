using KwikBilla.Application.Messaging.Incoming;

namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppValue
    {
        public string Messaging_Product { get; set; } = string.Empty;
        public WhatsAppMetadata? Metadata { get; set; }
        public List<WhatsAppContact> Contacts { get; set; } = [];
        public List<WhatsAppMessage> Messages { get; set; } = [];
        public List<WhatsAppStatus> Statuses { get; set; } = [];
    }
}