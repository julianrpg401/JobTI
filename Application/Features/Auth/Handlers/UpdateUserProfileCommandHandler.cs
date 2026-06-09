using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers
{
    public class UpdateUserProfileCommandHandler : ICommandHandler<UpdateUserProfileCommand, OperationResult<AuthUserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<UpdateUserProfileCommand> _validator;

        public UpdateUserProfileCommandHandler(
            IUnitOfWork unitOfWork,
            IValidator<UpdateUserProfileCommand> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<OperationResult<AuthUserDto>> HandleAsync(UpdateUserProfileCommand command, CancellationToken cancellationToken = default)
        {
            var validation = await _validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
            {
                return OperationResult<AuthUserDto>.Failure(validation.Errors[0].ErrorMessage);
            }

            var user = await _unitOfWork.Users.FirstOrDefaultAsync(x => x.Id == command.CurrentUserId, cancellationToken);
            if (user is null)
            {
                return OperationResult<AuthUserDto>.Failure("Usuario no encontrado.");
            }

            user.FirstName = command.FirstName.Trim();
            user.LastName = command.LastName.Trim();
            user.BirthDate = command.BirthDate;
            user.Bio = string.IsNullOrWhiteSpace(command.Bio) ? null : command.Bio.Trim();

            if (string.Equals(user.Role, "Candidate", StringComparison.OrdinalIgnoreCase))
            {
                var candidate = await _unitOfWork.Candidates
                    .FirstOrDefaultAsync(x => x.UserId == user.Id, cancellationToken);

                if (candidate is null)
                {
                    candidate = new Core.Entities.Candidate { UserId = user.Id };
                    _unitOfWork.Add(candidate);
                }

                candidate.Phone = string.IsNullOrWhiteSpace(command.Phone) ? null : command.Phone.Trim();
                candidate.Address = string.IsNullOrWhiteSpace(command.Address) ? null : command.Address.Trim();
            }

            else if (string.Equals(user.Role, "Recruiter", StringComparison.OrdinalIgnoreCase))
            {
                var recruiter = await _unitOfWork.Recruiters
                    .FirstOrDefaultAsync(x => x.UserId == user.Id, cancellationToken);

                if (recruiter is not null)
                {
                    recruiter.Phone = string.IsNullOrWhiteSpace(command.Phone) ? null : command.Phone.Trim();
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            var authUser = new AuthUserDto(user.Id, fullName, user.Email, user.Role);
            return OperationResult<AuthUserDto>.Success(authUser);
        }
    }
}
