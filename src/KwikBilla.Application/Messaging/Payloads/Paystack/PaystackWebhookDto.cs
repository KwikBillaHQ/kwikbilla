using System.Text.Json.Serialization;

namespace KwikBilla.Application.Messaging.Payloads.Paystack
{
    public class PaystackWebhookDto
    {
        [JsonPropertyName("event")]
        public string Event { get; set; } = default!;
        [JsonPropertyName("data")]
        public PaystackData Data { get; set; } = default!;

        public bool IsValid() =>
            this is not null && 
            !string.IsNullOrWhiteSpace(Event) && 
            Data is not null;
    }
}