using IMS.DTOs.Auth;

namespace IMS.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken);

    Task<string> VerifyOtpAsync(VerifyOtpRequestDto dto, CancellationToken cancellationToken);

    Task<string> ResendOtpAsync(ResendOtpRequestDto dto, CancellationToken cancellationToken);

    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken);
}
