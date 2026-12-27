using System.Text.Json.Serialization;

namespace KwikBilla.Application.Common.Models.Paystack
{
    public record PaystackSubaccountData(
         [property: JsonPropertyName("id")] long Id,
         [property: JsonPropertyName("subaccount_code")] string SubaccountCode,
         [property: JsonPropertyName("business_name")] string BusinessName,
         [property: JsonPropertyName("account_number")] string AccountNumber,
         [property: JsonPropertyName("account_name")] string? AccountName,
         [property: JsonPropertyName("settlement_bank")] string SettlementBank,
         [property: JsonPropertyName("percentage_charge")] decimal PercentageCharge,
         [property: JsonPropertyName("currency")] string Currency,
         [property: JsonPropertyName("is_verified")] bool IsVerified,
         [property: JsonPropertyName("active")] bool Active);
}