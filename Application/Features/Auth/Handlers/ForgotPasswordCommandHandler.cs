using System.Security.Cryptography;
using System.Text;
using Application.Abstractions.Auth;
using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers;

public class ForgotPasswordCommandHandler : ICommandHandler<ForgotPasswordCommand, OperationResult>
{
    private static readonly TimeSpan TokenTtl = TimeSpan.FromMinutes(30);

    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailVerificationService _emailService;
    private readonly IValidator<ForgotPasswordCommand> _validator;

    public ForgotPasswordCommandHandler(
        IUnitOfWork unitOfWork,
        IEmailVerificationService emailService,
        IValidator<ForgotPasswordCommand> validator)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _validator = validator;
    }

    public async Task<OperationResult> HandleAsync(ForgotPasswordCommand command, CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return OperationResult.Failure(validation.Errors[0].ErrorMessage);
        }

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);

        // Always return success to avoid email enumeration
        if (user is null || !user.IsEmailVerified)
        {
            return OperationResult.Success();
        }

        var rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace('+', '-').Replace('/', '_').TrimEnd('=');

        user.PasswordResetTokenHash = HashToken(normalizedEmail, rawToken);
        user.PasswordResetTokenExpiresAtUtc = DateTime.UtcNow.Add(TokenTtl);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var resetLink = $"{command.BaseUrl.TrimEnd('/')}/auth/resetpassword?email={Uri.EscapeDataString(normalizedEmail)}&token={Uri.EscapeDataString(rawToken)}";

        await _emailService.SendPasswordResetAsync(
            user.Email,
            $"{user.FirstName} {user.LastName}".Trim(),
            resetLink,
            cancellationToken);

        return OperationResult.Success();
    }

    internal static string HashToken(string normalizedEmail, string rawToken)
    {
        using var sha = SHA256.Create();
        var input = Encoding.UTF8.GetBytes($"{normalizedEmail}|{rawToken}");
        var hash = sha.ComputeHash(input);
        return Convert.ToHexString(hash);
    }
}
