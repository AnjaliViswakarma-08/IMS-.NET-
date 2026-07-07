using FluentValidation;
using IMS.DTOs.Shops;

namespace IMS.Validators;

public sealed class ShopApplyDtoValidator : AbstractValidator<ShopApplyDto>
{
    public ShopApplyDtoValidator()
    {
        RuleFor(x => x.ShopName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500);
        RuleFor(x => x.GstIn).NotEmpty().Length(15).Matches("^[a-zA-Z0-9]+$").WithMessage("GST IN must be 15 alphanumeric characters.");
        RuleFor(x => x.Email).EmailAddress().MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.Website).MaximumLength(300).When(x => !string.IsNullOrEmpty(x.Website));
        RuleFor(x => x.Phone).MaximumLength(20).When(x => !string.IsNullOrEmpty(x.Phone));
        RuleFor(x => x.Description).MaximumLength(1000).When(x => !string.IsNullOrEmpty(x.Description));
        RuleFor(x => x.Category).MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Category));
    }
}
