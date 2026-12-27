using FluentValidation;

namespace KwikBilla.Application.Items.UpdateItem
{
    public class UpdateItemValidator : AbstractValidator<UpdateItemCommand>
    {
        public UpdateItemValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Price).GreaterThan(0).PrecisionScale(18, 2, true);
            RuleFor(x => x.Description).MaximumLength(500);
        }
    }
}