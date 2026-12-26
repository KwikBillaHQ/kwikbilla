using System.Text.Json.Serialization;

namespace KwikBilla.Application.Common.Models.Paystack
{
    public class PaystackAccount
    {
        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; } = default!;
        [JsonPropertyName("account_name")]
        public string AccountName { get; set; } = default!;
    }
}