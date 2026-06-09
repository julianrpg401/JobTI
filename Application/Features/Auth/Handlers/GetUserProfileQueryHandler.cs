using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers
{
    public class GetUserProfileQueryHandler : IQueryHandler<GetUserProfileQuery, OperationResult<UserProfileDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetUserProfileQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<UserProfileDto>> HandleAsync(GetUserProfileQuery query, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == query.CurrentUserId, cancellationToken);

            if (user is null)
            {
                return OperationResult<UserProfileDto>.Failure("Usuario no encontrado.");
            }

            string? phone = null;
            string? address = null;
            decimal? averageRating = null;
            int ratingCount = 0;

            if (string.Equals(user.Role, "Candidate", StringComparison.OrdinalIgnoreCase))
            {
                var candidate = await _unitOfWork.Candidates
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserId == user.Id, cancellationToken);

                phone = candidate?.Phone;
                address = candidate?.Address;
            }
            else if (string.Equals(user.Role, "Recruiter", StringComparison.OrdinalIgnoreCase))
            {
                var recruiter = await _unitOfWork.Recruiters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.UserId == user.Id, cancellationToken);

                phone = recruiter?.Phone;
                averageRating = recruiter?.AverageRating;
                ratingCount = recruiter?.RatingCount ?? 0;
            }

            var fullName = $"{user.FirstName} {user.LastName}".Trim();
            var dto = new UserProfileDto(
                user.Id,
                fullName,
                user.FirstName,
                user.LastName,
                user.Email,
                user.Role,
                user.BirthDate,
                user.RegisterDate,
                phone,
                address,
                user.ProfilePhotoPath,
                user.Bio,
                averageRating,
                ratingCount);

            return OperationResult<UserProfileDto>.Success(dto);
        }
    }
}
