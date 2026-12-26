namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class InteractiveActionSectionRequest
    {
        public string Title { get; set; } = default!;
        public List<SectionRowRequest> Rows { get; set; } = [];
    }
}