using FluentValidation;

namespace KwikBilla.Application.Items.CreateItem
{
    public class CreateItemValidator : AbstractValidator<CreateItemCommand>
    {
        public CreateItemValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Price).GreaterThan(0).PrecisionScale(18, 2, true);
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}