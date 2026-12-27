using FluentValidation;

namespace KwikBilla.Application.Onboarding.CompleteOnboarding
{
    public class CompleteOnboardingValidator : AbstractValidator<CompleteOnboardingCommand>
    {
        public CompleteOnboardingValidator()
        {
            RuleFor(x => x.Code).NotEmpty().Matches("^[0-9]{6}$");
            RuleFor(x => x.Pin).NotEmpty().Matches("^[0-9]{6}$")
                .Must(p => p is null || (p.Distinct().Count() > 1 && p != "123456"))
                .WithMessage("Choose a PIN that's harder to guess");
            RuleFor(x => x.SessionId).NotEmpty();
        }
    }
}