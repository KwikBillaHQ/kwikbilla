using System.Text.Json.Serialization;

namespace KwikBilla.Application.Common.Models.Paystack
{
    public class PaystackCharge
    {
        [JsonPropertyName("authorization_url")]
        public string AuthorizationUrl { get; set; } = default!;
        [JsonPropertyName("access_code")]
        public string AccessCode { get; set; } = default!;
        [JsonPropertyName("reference")]
        public string Reference { get; set; } = default!;
    }
}