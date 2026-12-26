using FluentValidation;

namespace KwikBilla.Application.Payouts.ResolveAccount
{
    public class ResolveAccountValidator : AbstractValidator<ResolveAccountQuery>
    {
        public ResolveAccountValidator()
        {
            RuleFor(x => x.BankCode).NotEmpty().MaximumLength(20);
            RuleFor(x => x.AccountNumber).NotEmpty().Matches("^[0-9]{10}$");
        }
    }
}