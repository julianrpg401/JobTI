using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Application.Abstractions.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

internal class EmailVerificationService : IEmailVerificationService
{
    private readonly SmtpSettings _smtp;
    private readonly VerificationSettings _verification;
    private readonly ILogger<EmailVerificationService> _logger;

    public int CodeLength => _verification.CodeLength;
    public int MaxAttempts => _verification.MaxAttempts;
    public TimeSpan CodeTtl => TimeSpan.FromMinutes(_verification.CodeTtlMinutes);
    public TimeSpan ResendCooldown => TimeSpan.FromSeconds(_verification.ResendCooldownSeconds);

    public EmailVerificationService(IConfiguration configuration, ILogger<EmailVerificationService> logger)
    {
        _logger = logger;
        _smtp = configuration.GetSection("EmailSettings").Get<SmtpSettings>() ?? new SmtpSettings();
        _verification = configuration.GetSection("Verification").Get<VerificationSettings>() ?? new VerificationSettings();
        bool hmacKeyWasMissing = string.IsNullOrWhiteSpace(_verification.HmacKey);
        _verification.EnsureDefaults();
        if (hmacKeyWasMissing)
        {
            _logger.LogWarning("Verification:HmacKey no esta configurado en appsettings. Se esta usando una clave generada aleatoriamente que no persiste entre reinicios. Configura un valor fijo en produccion.");
        }
    }

    public string GenerateCode()
    {
        var upperExclusive = (int)Math.Pow(10, CodeLength);
        var number = RandomNumberGenerator.GetInt32(0, upperExclusive);
        return number.ToString($"D{CodeLength}");
    }

    public string HashCode(string normalizedEmail, string code)
    {
        var keyBytes = Convert.FromBase64String(_verification.HmacKey);
        using var hmac = new HMACSHA256(keyBytes);
        var payload = $"{normalizedEmail}|{code}";
        var bytes = Encoding.UTF8.GetBytes(payload);
        var hash = hmac.ComputeHash(bytes);
        return Convert.ToHexString(hash);
    }

    public bool VerifyCode(string normalizedEmail, string code, string expectedHash)
    {
        var computedHash = HashCode(normalizedEmail, code);
        var left = Encoding.UTF8.GetBytes(computedHash);
        var right = Encoding.UTF8.GetBytes(expectedHash);
        return left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);
    }

    public async Task SendVerificationCodeAsync(string recipientEmail, string recipientName, string code, CancellationToken cancellationToken = default)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_smtp.SenderEmail, _smtp.SenderName),
            Subject = "Codigo de verificacion de correo",
            Body = $"Hola {recipientName},\n\nTu codigo de verificacion es: {code}\n\nEste codigo expira en {CodeTtl.TotalMinutes:0} minutos.",
            IsBodyHtml = false
        };

        message.To.Add(recipientEmail);

        using var client = new SmtpClient(_smtp.SmtpServer, _smtp.Port)
        {
            EnableSsl = _smtp.EnableSsl,
            Credentials = new NetworkCredential(_smtp.Username, _smtp.Password)
        };

        await client.SendMailAsync(message, cancellationToken);
    }

    public async Task SendPasswordResetAsync(string recipientEmail, string recipientName, string resetLink, CancellationToken cancellationToken = default)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_smtp.SenderEmail, _smtp.SenderName),
            Subject = "Restablecer contrasena - JobTI",
            Body = $"Hola {recipientName},\n\nRecibimos una solicitud para restablecer tu contrasena.\n\nHaz clic en el siguiente enlace (expira en 30 minutos):\n{resetLink}\n\nSi no solicitaste este cambio, ignora este correo.",
            IsBodyHtml = false
        };

        message.To.Add(recipientEmail);

        using var client = new SmtpClient(_smtp.SmtpServer, _smtp.Port)
        {
            EnableSsl = _smtp.EnableSsl,
            Credentials = new NetworkCredential(_smtp.Username, _smtp.Password)
        };

        await client.SendMailAsync(message, cancellationToken);
    }

    public async Task SendApplicationReceivedAsync(string recruiterEmail, string recruiterName, string candidateName, string offerTitle, CancellationToken cancellationToken = default)
    {
        using var message = new MailMessage
        {
            From = new MailAddress(_smtp.SenderEmail, _smtp.SenderName),
            Subject = $"Nueva postulacion en '{offerTitle}' - JobTI",
            Body = $"Hola {recruiterName},\n\n{candidateName} se postulo a tu oferta '{offerTitle}'.\n\nInicia sesion en JobTI para revisar la postulacion.",
            IsBodyHtml = false
        };

        message.To.Add(recruiterEmail);

        using var client = new SmtpClient(_smtp.SmtpServer, _smtp.Port)
        {
            EnableSsl = _smtp.EnableSsl,
            Credentials = new NetworkCredential(_smtp.Username, _smtp.Password)
        };

        await client.SendMailAsync(message, cancellationToken);
    }

    private class SmtpSettings
    {
        public string SmtpServer { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string SenderName { get; set; } = "JobTI";
        public string SenderEmail { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool EnableSsl { get; set; } = true;
    }

    private class VerificationSettings
    {
        public string HmacKey { get; set; } = string.Empty;
        public int CodeLength { get; set; } = 6;
        public int MaxAttempts { get; set; } = 5;
        public int CodeTtlMinutes { get; set; } = 10;
        public int ResendCooldownSeconds { get; set; } = 60;

        public void EnsureDefaults()
        {
            if (CodeLength <= 0)
            {
                CodeLength = 6;
            }

            if (MaxAttempts <= 0)
            {
                MaxAttempts = 5;
            }

            if (CodeTtlMinutes <= 0)
            {
                CodeTtlMinutes = 10;
            }

            if (ResendCooldownSeconds < 0)
            {
                ResendCooldownSeconds = 60;
            }

            if (string.IsNullOrWhiteSpace(HmacKey))
            {
                var fallback = RandomNumberGenerator.GetBytes(32);
                HmacKey = Convert.ToBase64String(fallback);
            }
        }
    }
}
