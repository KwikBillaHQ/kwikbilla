using System.Text.Json.Serialization;

namespace KwikBilla.Application.Common.Models.Paystack
{
    public class PaystackBank
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = default!;
        [JsonPropertyName("code")]
        public string Code { get; set; } = default!;
        [JsonPropertyName("supports_transfer")]
        public bool SupportsTransfer { get; set; }
        [JsonPropertyName("type")]
        public string Type { get; set; } = default!;
        [JsonPropertyName("currency")]
        public string Currency { get; set; } = default!;
        [JsonPropertyName("active")]
        public bool IsActive { get; set; }
        [JsonPropertyName("is_deleted")]
        public bool IsDeleted { get; set; }
    }
}