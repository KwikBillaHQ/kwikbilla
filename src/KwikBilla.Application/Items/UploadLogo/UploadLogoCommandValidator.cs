using FluentValidation;
using KwikBilla.Domain.Common.Extensions;

namespace KwikBilla.Application.Items.UploadLogo
{
    public class UploadLogoCommandValidator : AbstractValidator<UploadLogoCommand>
    {
        public UploadLogoCommandValidator() => RuleFor(x => x.Content).NotEmpty()
            .Must(c => c.DetectContentType() is "image/jpeg" or "image/png" or "image/webp")
            .WithMessage("Upload a JPEG, PNG or WebP image");
    }
}