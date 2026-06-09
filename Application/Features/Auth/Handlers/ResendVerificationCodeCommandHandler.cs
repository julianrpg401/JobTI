using Application.Abstractions.Auth;
using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers;

public class ResendVerificationCodeCommandHandler : ICommandHandler<ResendVerificationCodeCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IValidator<ResendVerificationCodeCommand> _validator;

    public ResendVerificationCodeCommandHandler(
        IUnitOfWork unitOfWork,
        IEmailVerificationService emailVerificationService,
        IValidator<ResendVerificationCodeCommand> validator)
    {
        _unitOfWork = unitOfWork;
        _emailVerificationService = emailVerificationService;
        _validator = validator;
    }

    public async Task<OperationResult> HandleAsync(ResendVerificationCodeCommand command, CancellationToken cancellationToken = default)
    {
        var validation = await _validator.ValidateAsync(command, cancellationToken);
        if (!validation.IsValid)
        {
            return OperationResult.Failure(validation.Errors[0].ErrorMessage);
        }

        var normalizedEmail = command.Email.Trim().ToLowerInvariant();
        var user = await _unitOfWork.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);
        if (user is null)
        {
            return OperationResult.Success();
        }

        if (user.IsEmailVerified)
        {
            return OperationResult.Success();
        }

        if (user.EmailVerificationLastSentAtUtc is not null)
        {
            var elapsed = DateTime.UtcNow - user.EmailVerificationLastSentAtUtc.Value;
            if (elapsed < _emailVerificationService.ResendCooldown)
            {
                var seconds = Math.Max(1, (int)Math.Ceiling((_emailVerificationService.ResendCooldown - elapsed).TotalSeconds));
                return OperationResult.Failure($"Espera {seconds} segundos para reenviar el codigo.");
            }
        }

        var code = _emailVerificationService.GenerateCode();
        var hash = _emailVerificationService.HashCode(normalizedEmail, code);

        // Persist the new code BEFORE sending the email to avoid state inconsistency
        // if the SMTP call succeeds but the DB write later fails.
        user.EmailVerificationCodeHash = hash;
        user.EmailVerificationCodeExpiresAtUtc = DateTime.UtcNow.Add(_emailVerificationService.CodeTtl);
        user.EmailVerificationAttempts = 0;
        user.EmailVerificationLastSentAtUtc = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _emailVerificationService.SendVerificationCodeAsync(
            user.Email,
            $"{user.FirstName} {user.LastName}".Trim(),
            code,
            cancellationToken);
        return OperationResult.Success();
    }
}
