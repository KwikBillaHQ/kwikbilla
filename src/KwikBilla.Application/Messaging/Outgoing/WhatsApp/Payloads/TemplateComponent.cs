namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class TemplateComponent
    {
        public string Type { get; set; } = default!;
        public string? Sub_type { get; set; }
        public string? Index { get; set; }
        public List<TemplateParameter> Parameters { get; set; } = [];
    }
}