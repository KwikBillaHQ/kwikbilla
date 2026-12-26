namespace KwikBilla.Application.Messaging.Payloads.WhatsApp
{
    public class WhatsAppDocumentData
    {
        public string? Id { get; set; }
        public string? Mime_Type { get; set; }
        public string? Url { get; set; }
        public bool? IsVoice { get; set; }
    }
}