using KwikBilla.Domain.Common.Enums;

namespace KwikBilla.Application.Onboarding.GetOnboardingSession
{
    public record OnboardingSessionDto(OnboardingStep Step, SavedDetails? Details);
}