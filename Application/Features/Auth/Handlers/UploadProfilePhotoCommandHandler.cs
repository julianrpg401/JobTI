using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Handlers
{
    public class UploadProfilePhotoCommandHandler : ICommandHandler<UploadProfilePhotoCommand, OperationResult<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UploadProfilePhotoCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<string>> HandleAsync(UploadProfilePhotoCommand command, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users
                .FirstOrDefaultAsync(x => x.Id == command.CurrentUserId, cancellationToken);

            if (user is null)
            {
                return OperationResult<string>.Failure("Usuario no encontrado.");
            }

            user.ProfilePhotoPath = command.StoredPath;
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<string>.Success(command.StoredPath);
        }
    }
}
