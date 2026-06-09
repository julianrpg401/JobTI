using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Candidate.Handlers
{
    public class DeleteResumeCommandHandler : ICommandHandler<DeleteResumeCommand, OperationResult<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteResumeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<string>> HandleAsync(DeleteResumeCommand command, CancellationToken cancellationToken = default)
        {
            var candidateId = await _unitOfWork.Candidates
                .Where(x => x.UserId == command.CurrentUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!candidateId.HasValue)
                return OperationResult<string>.Failure("Candidato no encontrado.");

            var resume = await _unitOfWork.Resumes
                .FirstOrDefaultAsync(x => x.PublicId == command.ResumePublicId && x.CandidateId == candidateId.Value, cancellationToken);

            if (resume is null)
                return OperationResult<string>.Failure("CV no encontrado.");

            var hasApplications = await _unitOfWork.JobApplications
                .AnyAsync(x => x.ResumeId == resume.Id, cancellationToken);

            if (hasApplications)
                return OperationResult<string>.Failure("No puedes eliminar este CV porque está asociado a una o más postulaciones.");

            var storedPath = resume.FilePath;

            // If it was preferred, assign preference to another resume (if any)
            if (resume.IsPreferred == true)
            {
                var next = await _unitOfWork.Resumes
                    .Where(x => x.CandidateId == candidateId.Value && x.Id != resume.Id)
                    .OrderBy(x => x.Id)
                    .FirstOrDefaultAsync(cancellationToken);

                if (next is not null)
                    next.IsPreferred = true;
            }

            _unitOfWork.Remove(resume);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return OperationResult<string>.Success(storedPath);
        }
    }
}
