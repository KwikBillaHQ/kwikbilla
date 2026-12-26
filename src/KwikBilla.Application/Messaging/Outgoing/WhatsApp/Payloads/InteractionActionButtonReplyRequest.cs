namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class InteractionActionButtonReplyRequest
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
    }
}