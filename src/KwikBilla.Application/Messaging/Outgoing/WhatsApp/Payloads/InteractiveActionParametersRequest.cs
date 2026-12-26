namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class InteractiveActionParametersRequest
    {
        public string Display_text { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}