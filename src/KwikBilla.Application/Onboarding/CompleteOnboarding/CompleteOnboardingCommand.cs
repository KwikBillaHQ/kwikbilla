using System.Text.Json.Serialization;

namespace KwikBilla.Application.Onboarding.CompleteOnboarding
{
    public record CompleteOnboardingCommand(string Code, string Pin)
    {
        [JsonIgnore]
        public Guid SessionId { get; init; }
    }
}