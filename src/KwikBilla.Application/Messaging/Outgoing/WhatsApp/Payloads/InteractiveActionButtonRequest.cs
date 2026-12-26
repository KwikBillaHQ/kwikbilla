namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class InteractiveActionButtonRequest
    {
        public string Type { get; set; } = default!;
        public InteractionActionButtonReplyRequest Reply { get; set; } = default!;
    }
}