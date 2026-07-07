namespace IMS.Interfaces;

public interface IOtpService
{
    Task<string> GenerateAndSendAsync(int userId, string email, CancellationToken cancellationToken);

    Task<bool> VerifyAsync(int userId, string otpCode, CancellationToken cancellationToken);
}
