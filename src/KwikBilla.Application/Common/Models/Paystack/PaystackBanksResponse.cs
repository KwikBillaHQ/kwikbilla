using System.Text.Json.Serialization;

namespace KwikBilla.Application.Common.Models.Paystack
{
    public class PaystackBanksResponse
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }
        [JsonPropertyName("message")]
        public string Message { get; set; } = default!;
        [JsonPropertyName("data")]
        public List<PaystackBank> Data { get; set; } = [];
    }
}