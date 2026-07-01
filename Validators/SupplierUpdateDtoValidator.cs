using FluentValidation;
using IMS.DTOs.Suppliers;

namespace IMS.Validators;

public sealed class SupplierUpdateDtoValidator : AbstractValidator<SupplierUpdateDto>
{
    public SupplierUpdateDtoValidator()
    {
        RuleFor(supplier => supplier.SupplierName).NotEmpty().MaximumLength(150);
        RuleFor(supplier => supplier.ContactPerson).NotEmpty().MaximumLength(150);
        RuleFor(supplier => supplier.Phone).NotEmpty().Matches("^\\+?[0-9]{7,15}$");
        RuleFor(supplier => supplier.Email).NotEmpty().EmailAddress();
        RuleFor(supplier => supplier.Address).NotEmpty().MaximumLength(250);
    }
}
