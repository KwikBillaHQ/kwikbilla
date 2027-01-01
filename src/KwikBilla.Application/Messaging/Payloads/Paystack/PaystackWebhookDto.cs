namespace KwikBilla.Application.Messaging.Payloads.Paystack
{
    public class PaystackWebhookDto
    {
        public string Event { get; set; } = default!;
        public PaystackData Data { get; set; } = default!;

        public bool IsValid() =>
            this is not null && 
            !string.IsNullOrWhiteSpace(Event) && 
            Data is not null;
    }
}