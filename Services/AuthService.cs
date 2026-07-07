using IMS.Data;
using IMS.DTOs.Auth;
using IMS.Helpers;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IMS.Services;

public sealed class AuthService : IAuthService
{
    private readonly AppDbContext _dbContext;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IOtpService _otpService;

    public AuthService(
        AppDbContext dbContext,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher,
        IOtpService otpService)
    {
        _dbContext = dbContext;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _otpService = otpService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto dto, CancellationToken cancellationToken)
    {
        if (await _dbContext.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower(), cancellationToken))
        {
            throw new ConflictException("An account with this email already exists.");
        }

        var user = new User
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email.ToLower(),
            IsEmailVerified = false,
            IsAdmin = false,
            CreatedDate = DateTime.UtcNow
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _otpService.GenerateAndSendAsync(user.UserId, user.Email, cancellationToken);

        return new AuthResponseDto
        {
            UserId = user.UserId,
            FullName = $"{user.FirstName} {user.LastName}",
            Token = string.Empty,
            IsAdmin = false,
            OwnedShopId = null,
            StaffShopIds = new List<int>()
        };
    }

    public async Task<string> VerifyOtpAsync(VerifyOtpRequestDto dto, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");

        if (user.IsEmailVerified)
        {
            return "Email is already verified.";
        }

        var isValid = await _otpService.VerifyAsync(user.UserId, dto.OtpCode, cancellationToken);
        if (!isValid)
        {
            throw new UnauthorizedAccessException("Invalid or expired OTP.");
        }

        user.IsEmailVerified = true;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return "Email verified successfully.";
    }

    public async Task<string> ResendOtpAsync(ResendOtpRequestDto dto, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower(), cancellationToken)
            ?? throw new NotFoundException("User not found.");

        if (user.IsEmailVerified)
        {
            return "Email is already verified.";
        }

        await _otpService.GenerateAndSendAsync(user.UserId, user.Email, cancellationToken);

        return "OTP resent successfully.";
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower(), cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (!user.IsEmailVerified)
        {
            throw new UnauthorizedAccessException("Please verify your email before logging in.");
        }

        var (token, expiresAtUtc) = _tokenService.CreateToken(user);

        // Load shop context
        var ownedShop = await _dbContext.Shops
            .AsNoTracking()
            .Where(s => s.OwnerId == user.UserId && s.Status == "Approved")
            .Select(s => (int?)s.ShopId)
            .FirstOrDefaultAsync(cancellationToken);

        var staffShopIds = await _dbContext.ShopStaff
            .AsNoTracking()
            .Where(ss => ss.UserId == user.UserId && ss.Status == "Active")
            .Select(ss => ss.ShopId)
            .ToListAsync(cancellationToken);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAtUtc = expiresAtUtc,
            UserId = user.UserId,
            FullName = $"{user.FirstName} {user.LastName}",
            IsAdmin = user.IsAdmin,
            OwnedShopId = ownedShop,
            StaffShopIds = staffShopIds
        };
    }
}
