using FluentValidation;

namespace KwikBilla.Application.Orders.AcceptOrder
{
    public class AcceptOrderCommandValidator : AbstractValidator<AcceptOrderCommand>
    {
        public AcceptOrderCommandValidator() =>
            RuleFor(x => x.DeliveryFee).InclusiveBetween(0, 1_000_000)
                .PrecisionScale(18, 2, true);
    }
}