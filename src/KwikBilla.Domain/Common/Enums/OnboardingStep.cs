using System.Text.Json.Serialization;

namespace KwikBilla.Domain.Common.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OnboardingStep
    {
        Start = 1,
        PendingVerification,
        Complete = 99
    }
}