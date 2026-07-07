using FluentValidation;
using IMS.DTOs.Auth;

namespace IMS.Validators;

public sealed class VerifyOtpRequestDtoValidator : AbstractValidator<VerifyOtpRequestDto>
{
    public VerifyOtpRequestDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.OtpCode).NotEmpty().Length(6).Matches("^[0-9]+$").WithMessage("OTP must be 6 digits.");
    }
}
