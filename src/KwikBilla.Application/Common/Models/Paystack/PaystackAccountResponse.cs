using System.Text.Json.Serialization;

namespace KwikBilla.Application.Common.Models.Paystack
{
    public class PaystackAccountResponse
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }
        [JsonPropertyName("message")]
        public string Message { get; set; } = default!;
        [JsonPropertyName("data")]
        public PaystackAccount Data { get; set; } = default!;
    }
}