namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class InteractiveMessageRequest
    {
        public string Type { get; set; } = "list";
        public InteractiveHeaderRequest Header { get; set; } = default!;
        public InteractiveBodyRequest Body { get; set; } = default!;
        public InteractiveFooterRequest Footer { get; set; } = default!;
        public InteractiveActionRequest Action { get; set; } = default!;
    }
}