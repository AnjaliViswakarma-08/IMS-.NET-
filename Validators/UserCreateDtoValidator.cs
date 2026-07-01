using FluentValidation;
using IMS.DTOs.Users;
using IMS.Helpers;

namespace IMS.Validators;

public sealed class UserCreateDtoValidator : AbstractValidator<UserCreateDto>
{
    public UserCreateDtoValidator()
    {
        RuleFor(user => user.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(user => user.LastName).NotEmpty().MaximumLength(100);
        RuleFor(user => user.Age).GreaterThan(18);
        RuleFor(user => user.Gender).NotEmpty().MaximumLength(20);
        RuleFor(user => user.Address).NotEmpty().MaximumLength(250);
        RuleFor(user => user.Phone).NotEmpty().Matches("^\\+?[0-9]{7,15}$");
        RuleFor(user => user.Email).NotEmpty().EmailAddress();
        RuleFor(user => user.Role).NotEmpty().Must(role => role is RoleNames.Admin or RoleNames.Manager or RoleNames.Employee)
            .WithMessage("Role must be Admin, Manager, or Employee.");
        RuleFor(user => user.Password).NotEmpty().MinimumLength(6);
    }
}
