namespace KwikBilla.Application.Messaging.Outgoing.WhatsApp.Payloads
{
    public class InteractiveActionRequest
    {
        public string Button { get; set; } = default!;
        public List<InteractiveActionSectionRequest> Sections { get; set; } = default!;
        public List<InteractiveActionButtonRequest> Buttons { get; set; } = default!;
        public string Name { get; set; } = default!;
        public InteractiveActionParametersRequest Parameters { get; set; } = default!;
    }
}