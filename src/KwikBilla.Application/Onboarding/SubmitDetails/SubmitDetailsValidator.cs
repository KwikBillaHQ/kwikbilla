using FluentValidation;

namespace KwikBilla.Application.Onboarding.SubmitDetails
{
    public class SubmitDetailsValidator : AbstractValidator<SubmitDetailsCommand>
    {
        public SubmitDetailsValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.BusinessName).NotEmpty().MaximumLength(200);

            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);

            RuleFor(x => x.BankCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.AccountNumber)
                .NotEmpty()
                .Matches("^[0-9]{10}$")
                .WithMessage("Enter a 10-digit account number");

            RuleFor(x => x.Agreed)
                .Equal(true)
                .WithMessage("You must accept the terms and privacy notice");

            RuleFor(x => x.SessionId).NotEmpty();
        }
    }
}