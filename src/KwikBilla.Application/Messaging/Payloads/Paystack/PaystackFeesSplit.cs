using System.Text.Json.Serialization;

namespace KwikBilla.Application.Messaging.Payloads.Paystack
{
    public class PaystackFeesSplit
    {
        [JsonPropertyName("paystack")]
        public long Paystack { get; set; }

        [JsonPropertyName("integration")]
        public long Integration { get; set; }

        [JsonPropertyName("subaccount")]
        public long Subaccount { get; set; }
    }
}