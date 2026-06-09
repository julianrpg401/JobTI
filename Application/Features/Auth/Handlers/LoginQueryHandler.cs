using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers
{
    public class LoginQueryHandler : IQueryHandler<LoginRequest, OperationResult<AuthUserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IValidator<LoginRequest> _validator;

        public LoginQueryHandler(
            IUnitOfWork unitOfWork,
            IPasswordHasher<User> passwordHasher,
            IValidator<LoginRequest> validator)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _validator = validator;
        }

        public async Task<OperationResult<AuthUserDto>> HandleAsync(LoginRequest query, CancellationToken cancellationToken = default)
        {
            var validation = await _validator.ValidateAsync(query, cancellationToken);
            if (!validation.IsValid)
            {
                return OperationResult<AuthUserDto>.Failure(validation.Errors[0].ErrorMessage);
            }

            var normalizedEmail = query.Email.Trim().ToLowerInvariant();
            var user = await _unitOfWork.Users.FirstOrDefaultAsync(x => x.Email == normalizedEmail, cancellationToken);
            if (user is null)
            {
                return OperationResult<AuthUserDto>.Failure("Correo o contrasena invalidos.");
            }

            var passwordResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, query.Password);
            if (passwordResult == PasswordVerificationResult.Failed)
            {
                return OperationResult<AuthUserDto>.Failure("Correo o contrasena invalidos.");
            }

            if (!user.IsEmailVerified)
            {
                return OperationResult<AuthUserDto>.Failure("Debes verificar tu correo antes de iniciar sesion.");
            }

            return OperationResult<AuthUserDto>.Success(ToAuthUser(user));
        }

        private static AuthUserDto ToAuthUser(User user)
        {
            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            return new AuthUserDto(user.Id, fullName, user.Email, user.Role);
        }
    }
}
