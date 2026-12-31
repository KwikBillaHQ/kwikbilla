namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class TemplateRequest
    {
        public string Name { get; set; } = default!;
        public TemplateLanguage Language { get; set; } = default!;
        public List<TemplateComponent> Components { get; set; } = [];
    }
}