namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppContact
    {
        public WhatsAppProfile? Profile { get; set; }
        public string Wa_Id { get; set; } = string.Empty;
    }
}