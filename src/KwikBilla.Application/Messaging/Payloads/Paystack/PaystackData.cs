using System.Text.Json.Serialization;

namespace KwikBilla.Application.Messaging.Payloads.Paystack
{
    public class PaystackData
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("reference")]
        public string Reference { get; set; } = default!;
        [JsonPropertyName("status")]
        public string Status { get; set; } = default!;
        [JsonPropertyName("amount")]
        public int Amount { get; set; }
        [JsonPropertyName("currency")]
        public string Currency { get; set; } = default!;
        [JsonPropertyName("transfer_code")]
        public string Transfer_code { get; set; } = default!;
        [JsonPropertyName("fees")]
        public long? Fees { get; set; }

        [JsonPropertyName("fees_split")]
        public PaystackFeesSplit? FeesSplit { get; set; }
    }
}