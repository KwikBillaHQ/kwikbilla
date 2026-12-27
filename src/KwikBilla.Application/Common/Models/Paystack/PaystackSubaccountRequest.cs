using System.Text.Json.Serialization;

namespace KwikBilla.Application.Common.Models.Paystack
{
    public record PaystackSubaccountRequest(
        [property: JsonPropertyName("business_name")] string BusinessName,
        [property: JsonPropertyName("settlement_bank")] string SettlementBank,
        [property: JsonPropertyName("account_number")] string AccountNumber,
        [property: JsonPropertyName("percentage_charge")] decimal PercentageCharge);
}