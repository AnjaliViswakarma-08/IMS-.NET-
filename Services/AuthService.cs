using IMS.DTOs.Auth;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.AspNetCore.Identity;

namespace IMS.Services;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(IUserRepository userRepository, ITokenService tokenService, IPasswordHasher<User> passwordHasher)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var (token, expiresAtUtc) = _tokenService.CreateToken(user);
        return new AuthResponseDto
        {
            Token = token,
            Role = user.Role,
            ExpiresAtUtc = expiresAtUtc,
            UserId = user.UserId,
            FullName = $"{user.FirstName} {user.LastName}"
        };
    }
}
