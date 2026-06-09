using System.Security.Cryptography;
using System.Text;
using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers;

public class ResetPasswordCommandHandler : ICommandHandler<ResetPasswordCommand, OperationResult>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IValidator<ResetPasswordCommand> _validator;

    public ResetPasswordCommandHandler(
        IUnitOfWork unitOfWork,
        IPasswordHasher<User> passwordHasher,
        IValidator<ResetPasswordCommand> validator)
    {
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _validator = validator;
    }

    public async Task<OperationResult> HandleAsync(ResetPasswordCommand command, CancellationToken cancellationToken = default)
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
            return OperationResult.Failure("El enlace no es valido o ya expiro.");
        }

        if (string.IsNullOrWhiteSpace(user.PasswordResetTokenHash) ||
            user.PasswordResetTokenExpiresAtUtc is null ||
            user.PasswordResetTokenExpiresAtUtc.Value < DateTime.UtcNow)
        {
            return OperationResult.Failure("El enlace no es valido o ya expiro.");
        }

        var expectedHash = ForgotPasswordCommandHandler.HashToken(normalizedEmail, command.Token.Trim());
        var left = Encoding.UTF8.GetBytes(expectedHash);
        var right = Encoding.UTF8.GetBytes(user.PasswordResetTokenHash);
        var isValid = left.Length == right.Length && CryptographicOperations.FixedTimeEquals(left, right);

        if (!isValid)
        {
            return OperationResult.Failure("El enlace no es valido o ya expiro.");
        }

        user.PasswordHash = _passwordHasher.HashPassword(user, command.NewPassword);
        user.PasswordResetTokenHash = null;
        user.PasswordResetTokenExpiresAtUtc = null;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return OperationResult.Success();
    }
}
