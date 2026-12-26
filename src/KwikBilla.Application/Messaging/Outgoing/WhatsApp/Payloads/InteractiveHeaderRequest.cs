namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class InteractiveHeaderRequest
    {
        public string Type { get; set; } = "text";
        public string Text { get; set; } = default!;
    }
}