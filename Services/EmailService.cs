using IMS.Helpers;
using IMS.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace IMS.Services;

public sealed class EmailService : IEmailService
{
    private readonly SmtpOptions _options;

    public EmailService(IOptions<SmtpOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendOtpAsync(string toEmail, string otpCode, CancellationToken cancellationToken)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("IMS Platform", _options.Username));
        message.To.Add(new MailboxAddress(string.Empty, toEmail));
        message.Subject = $"IMS — Your Verification Code: {otpCode}";

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = $"""
                <div style="font-family: 'Segoe UI', Arial, sans-serif; max-width: 480px; margin: 0 auto; padding: 32px; background: #f8fafc; border-radius: 16px;">
                    <h2 style="color: #0f172a; margin: 0 0 8px;">Verify your email</h2>
                    <p style="color: #64748b; margin: 0 0 24px;">Use the code below to complete your registration on IMS.</p>
                    <div style="background: #0f172a; color: #7dd3fc; font-size: 32px; font-weight: 700; letter-spacing: 8px; text-align: center; padding: 20px; border-radius: 12px; margin: 0 0 24px;">
                        {otpCode}
                    </div>
                    <p style="color: #94a3b8; font-size: 14px; margin: 0;">This code expires in 10 minutes. If you didn't request this, ignore this email.</p>
                </div>
                """
        };
        message.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        await client.ConnectAsync(_options.Host, _options.Port, SecureSocketOptions.StartTls, cancellationToken);
        await client.AuthenticateAsync(_options.Username, _options.Password, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
