using System.Text.Json.Serialization;

namespace KwikBilla.Application.Common.Models.Paystack
{
    public record PaystackSubaccountResponse(
        [property: JsonPropertyName("status")] bool Status,
        [property: JsonPropertyName("message")] string Message,
        [property: JsonPropertyName("data")] PaystackSubaccountData? Data);
}