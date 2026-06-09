using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Candidate.Handlers
{
    public class SetPreferredResumeCommandHandler : ICommandHandler<SetPreferredResumeCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SetPreferredResumeCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> HandleAsync(SetPreferredResumeCommand command, CancellationToken cancellationToken = default)
        {
            var candidateId = await _unitOfWork.Candidates
                .Where(x => x.UserId == command.CurrentUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!candidateId.HasValue)
            {
                return OperationResult.Failure("Candidato no encontrado.");
            }

            var resumes = await _unitOfWork.Resumes
                .Where(x => x.CandidateId == candidateId.Value)
                .ToListAsync(cancellationToken);

            var selected = resumes.FirstOrDefault(x => x.PublicId == command.ResumePublicId);
            if (selected is null)
            {
                return OperationResult.Failure("No se encontro el CV seleccionado.");
            }

            foreach (var resume in resumes)
            {
                resume.IsPreferred = resume.PublicId == command.ResumePublicId;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult.Success();
        }
    }
}
