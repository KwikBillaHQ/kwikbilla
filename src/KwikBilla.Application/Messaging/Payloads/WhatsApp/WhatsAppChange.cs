namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppChange
    {
        public string Field { get; set; } = string.Empty;
        public WhatsAppValue? Value { get; set; }
    }
}