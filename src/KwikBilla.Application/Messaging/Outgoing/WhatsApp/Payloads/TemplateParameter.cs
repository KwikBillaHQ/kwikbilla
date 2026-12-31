namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class TemplateParameter
    {
        public string Type { get; set; } = default!;
        public string? Text { get; set; }
        public string? Payload { get; set; }
        public TemplateDocument? Document { get; set; }
    }
}