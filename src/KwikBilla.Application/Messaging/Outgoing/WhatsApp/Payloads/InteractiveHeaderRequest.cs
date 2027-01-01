namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class InteractiveHeaderRequest
    {
        public string Type { get; set; } = default!;
        public string Text { get; set; } = default!;
        public TemplateDocument Document { get; set; } = default!;
    }
}