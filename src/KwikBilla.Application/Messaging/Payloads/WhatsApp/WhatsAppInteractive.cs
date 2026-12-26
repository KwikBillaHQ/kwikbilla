namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppInteractive
    {
        public string Type { get; set; } = string.Empty;
        public WhatsAppListReply? List_Reply { get; set; }
        public WhatsAppButtonReply? Button_Reply { get; set; }
    }
}