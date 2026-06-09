using Application.Abstractions.Auth;
using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers;

public class VerifyEmailCodeCommandHandler : ICommandHandler<VerifyEmailCodeCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailVerificationService _emailVerificationService;
    private readonly IValidator<VerifyEmailCodeCommand> _validator;

    public VerifyEmailCodeCommandHandler(
        IUnitOfWork unitOfWork,
        IEmailVerificationService emailVerificationService,
        IValidator<VerifyEmailCodeCommand> validator)
    {
        _unitOfWork = unitOfWork;
        _emailVerificationService = emailVerificationService;
        _validator = validator;
    }

    public async Task<OperationResult> HandleAsync(VerifyEmailCodeCommand command, CancellationToken cancellationToken = default)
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
            return OperationResult.Failure("No encontramos una cuenta asociada a ese correo.");
        }

        if (user.IsEmailVerified)
        {
            return OperationResult.Success();
        }

        if (user.EmailVerificationAttempts >= _emailVerificationService.MaxAttempts)
        {
            return OperationResult.Failure("Superaste el maximo de intentos. Solicita un nuevo codigo.");
        }

        if (string.IsNullOrWhiteSpace(user.EmailVerificationCodeHash) ||
            user.EmailVerificationCodeExpiresAtUtc is null ||
            user.EmailVerificationCodeExpiresAtUtc.Value < DateTime.UtcNow)
        {
            return OperationResult.Failure("El codigo expiro. Solicita uno nuevo.");
        }

        var isValidCode = _emailVerificationService.VerifyCode(normalizedEmail, command.Code.Trim(), user.EmailVerificationCodeHash);
        if (!isValidCode)
        {
            user.EmailVerificationAttempts += 1;
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult.Failure("Codigo invalido.");
        }

        user.IsEmailVerified = true;
        user.EmailVerifiedAtUtc = DateTime.UtcNow;
        user.EmailVerificationCodeHash = null;
        user.EmailVerificationCodeExpiresAtUtc = null;
        user.EmailVerificationAttempts = 0;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OperationResult.Success();
    }
}
