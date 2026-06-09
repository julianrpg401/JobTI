using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recruiter.Handlers
{
    public class DeleteOfferCommandHandler : ICommandHandler<DeleteOfferCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteOfferCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> HandleAsync(DeleteOfferCommand command, CancellationToken cancellationToken = default)
        {
            var offer = await _unitOfWork.JobOffers
                .Include(o => o.Recruiter)
                .FirstOrDefaultAsync(o => o.PublicId == command.OfferPublicId && o.Recruiter != null && o.Recruiter.UserId == command.RecruiterUserId, cancellationToken);

            if (offer is null)
                return OperationResult.Failure("Oferta no encontrada.");

            _unitOfWork.Remove(offer);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult.Success();
        }
    }
}
