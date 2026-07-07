using IMS.Data;
using IMS.Interfaces;
using IMS.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace IMS.Services;

public sealed class OtpService : IOtpService
{
    private readonly AppDbContext _dbContext;
    private readonly IEmailService _emailService;
    private readonly int _expiryMinutes;

    public OtpService(AppDbContext dbContext, IEmailService emailService)
    {
        _dbContext = dbContext;
        _emailService = emailService;

        var envExpiry = Environment.GetEnvironmentVariable("OTP_EXPIRY_MINUTES");
        _expiryMinutes = int.TryParse(envExpiry, out var minutes) ? minutes : 10;
    }

    public async Task<string> GenerateAndSendAsync(int userId, string email, CancellationToken cancellationToken)
    {
        // Invalidate previous unused OTPs
        var previousOtps = await _dbContext.OtpVerifications
            .Where(otp => otp.UserId == userId && !otp.IsUsed)
            .ToListAsync(cancellationToken);

        foreach (var previous in previousOtps)
        {
            previous.IsUsed = true;
        }

        var otpCode = GenerateCode();
        var verification = new OtpVerification
        {
            UserId = userId,
            OtpCode = otpCode,
            ExpiresAt = DateTime.UtcNow.AddMinutes(_expiryMinutes),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        };

        await _dbContext.OtpVerifications.AddAsync(verification, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _emailService.SendOtpAsync(email, otpCode, cancellationToken);

        return otpCode;
    }

    public async Task<bool> VerifyAsync(int userId, string otpCode, CancellationToken cancellationToken)
    {
        var verification = await _dbContext.OtpVerifications
            .Where(otp => otp.UserId == userId && otp.OtpCode == otpCode && !otp.IsUsed)
            .OrderByDescending(otp => otp.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (verification is null)
        {
            return false;
        }

        if (verification.ExpiresAt < DateTime.UtcNow)
        {
            return false;
        }

        verification.IsUsed = true;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static string GenerateCode()
    {
        return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
    }
}
