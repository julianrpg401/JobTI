using Application.Abstractions.Persistence;
using Application.Abstractions.Auth;
using Application.Common;
using Application.CQRS;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Auth.Handlers
{
    public class RegisterCommandHandler : ICommandHandler<RegisterRequest, OperationResult<AuthUserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IEmailVerificationService _emailVerificationService;
        private readonly IValidator<RegisterRequest> _validator;
        private readonly ILogger<RegisterCommandHandler> _logger;

        public RegisterCommandHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher<User> passwordHasher,
            IEmailVerificationService emailVerificationService,
            IValidator<RegisterRequest> validator,
            ILogger<RegisterCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _emailVerificationService = emailVerificationService;
            _validator = validator;
            _logger = logger;
        }

        public async Task<OperationResult<AuthUserDto>> HandleAsync(RegisterRequest command, CancellationToken cancellationToken = default)
        {
            var validation = await _validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
            {
                return OperationResult<AuthUserDto>.Failure(validation.Errors[0].ErrorMessage);
            }

            var normalizedEmail = command.Email.Trim().ToLowerInvariant();
            var exists = await _unitOfWork.Users.AnyAsync(x => x.Email == normalizedEmail, cancellationToken);
            if (exists)
            {
                return OperationResult<AuthUserDto>.Failure("El correo ya esta registrado.");
            }

            var user = new User
            {
                FirstName = command.FirstName.Trim(),
                LastName = command.LastName.Trim(),
                Email = normalizedEmail,
                BirthDate = command.BirthDate,
                Role = command.Role.Trim(),
                IsEmailVerified = false
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, command.Password);

            var verificationCode = _emailVerificationService.GenerateCode();
            user.EmailVerificationCodeHash = _emailVerificationService.HashCode(normalizedEmail, verificationCode);
            user.EmailVerificationCodeExpiresAtUtc = DateTime.UtcNow.Add(_emailVerificationService.CodeTtl);
            user.EmailVerificationAttempts = 0;
            user.EmailVerificationLastSentAtUtc = DateTime.UtcNow;

            _unitOfWork.Add(user);

            if (user.Role == "Candidate")
            {
                _unitOfWork.Add(new Core.Entities.Candidate
                {
                    User = user,
                    Phone = string.IsNullOrWhiteSpace(command.Phone) ? null : command.Phone.Trim(),
                    Address = string.IsNullOrWhiteSpace(command.Address) ? null : command.Address.Trim()
                });
            }
            else
            {
                _unitOfWork.Add(new Core.Entities.Recruiter
                {
                    User = user
                });
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            try
            {
                await _emailVerificationService.SendVerificationCodeAsync(
                    user.Email,
                    $"{user.FirstName} {user.LastName}".Trim(),
                    verificationCode,
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "No se pudo enviar el email de verificacion al usuario {Email}.", user.Email);
            }

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            return OperationResult<AuthUserDto>.Success(new AuthUserDto(user.Id, fullName, user.Email, user.Role));
        }
    }
}
