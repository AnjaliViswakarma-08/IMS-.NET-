using FluentValidation;
using IMS.DTOs.Products;

namespace IMS.Validators;

public sealed class ProductUpdateDtoValidator : AbstractValidator<ProductUpdateDto>
{
    public ProductUpdateDtoValidator()
    {
        RuleFor(product => product.ProductName).NotEmpty().MaximumLength(150);
        RuleFor(product => product.Description).NotEmpty().MaximumLength(500);
        RuleFor(product => product.Price).GreaterThan(0);
        RuleFor(product => product.QuantityInStock).GreaterThanOrEqualTo(0);
        RuleFor(product => product.SupplierId).GreaterThan(0);
    }
}
