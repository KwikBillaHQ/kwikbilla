using FluentValidation;

namespace KwikBilla.Application.Orders.Checkout
{
    public class CheckoutCommandValidator : AbstractValidator<CheckoutCommand>
    {
        public CheckoutCommandValidator()
        {
            RuleFor(x => x.CustomerName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Note).MaximumLength(500);
            RuleFor(x => x.Items).NotEmpty()
                .Must(l => l is null || l.Count <= 50)
                .Must(l => l is null || l.Select(i => i.ItemId).Distinct().Count() == l.Count)
                .WithMessage("Check the items in your cart");
            RuleForEach(x => x.Items)
                .ChildRules(l => l.RuleFor(i => i.Quantity).InclusiveBetween(1, 1000));
        }
    }
}