namespace IMS.DTOs.Auth;

public sealed class VerifyOtpRequestDto
{
    public string Email { get; set; } = string.Empty;

    public string OtpCode { get; set; } = string.Empty;
}
