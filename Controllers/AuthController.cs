using IMS.DTOs.Auth;
using IMS.Helpers;
using IMS.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IMS.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Registers a new user and sends an OTP verification code.</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterRequestDto dto, CancellationToken cancellationToken)
    {
        var response = await _authService.RegisterAsync(dto, cancellationToken);
        return Ok(ApiResponse<AuthResponseDto>.Ok(response, "Registration successful. Please verify your email with the OTP sent."));
    }

    /// <summary>Verifies a user's email with the 6-digit OTP code.</summary>
    [AllowAnonymous]
    [HttpPost("verify-otp")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<string>>> VerifyOtp([FromBody] VerifyOtpRequestDto dto, CancellationToken cancellationToken)
    {
        var message = await _authService.VerifyOtpAsync(dto, cancellationToken);
        return Ok(ApiResponse<string>.Ok(message, "Email verification process completed."));
    }

    /// <summary>Resends a new verification OTP code to the user's email.</summary>
    [AllowAnonymous]
    [HttpPost("resend-otp")]
    [ProducesResponseType(typeof(ApiResponse<string>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<string>>> ResendOtp([FromBody] ResendOtpRequestDto dto, CancellationToken cancellationToken)
    {
        var message = await _authService.ResendOtpAsync(dto, cancellationToken);
        return Ok(ApiResponse<string>.Ok(message, "Verification OTP has been resent."));
    }

    /// <summary>Authenticates a user and returns a JWT token with their shop/staff profile claims.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var response = await _authService.LoginAsync(dto, cancellationToken);
        return Ok(ApiResponse<AuthResponseDto>.Ok(response, "Login successful."));
    }
}
