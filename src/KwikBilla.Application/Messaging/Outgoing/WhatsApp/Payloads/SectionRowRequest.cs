namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class SectionRowRequest
    {
        public string Id { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
    }
}