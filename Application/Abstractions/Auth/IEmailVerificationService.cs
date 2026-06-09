namespace Application.Abstractions.Auth;

public interface IEmailVerificationService
{
    int CodeLength { get; }
    int MaxAttempts { get; }
    TimeSpan CodeTtl { get; }
    TimeSpan ResendCooldown { get; }

    string GenerateCode();
    string HashCode(string normalizedEmail, string code);
    bool VerifyCode(string normalizedEmail, string code, string expectedHash);
    Task SendVerificationCodeAsync(string recipientEmail, string recipientName, string code, CancellationToken cancellationToken = default);
    Task SendPasswordResetAsync(string recipientEmail, string recipientName, string resetLink, CancellationToken cancellationToken = default);
    Task SendApplicationReceivedAsync(string recruiterEmail, string recruiterName, string candidateName, string offerTitle, CancellationToken cancellationToken = default);
}
