using FluentValidation;

namespace KwikBilla.Application.Orders.OrderActions
{
    public class OrderActionCommandValidator : AbstractValidator<OrderActionCommand>
    {
        public OrderActionCommandValidator()
        {
            RuleFor(x => x.From).NotEmpty();
            RuleFor(x => x.OrderId).NotEmpty();
            RuleFor(x => x.Action).IsInEnum();
        }
    }
}