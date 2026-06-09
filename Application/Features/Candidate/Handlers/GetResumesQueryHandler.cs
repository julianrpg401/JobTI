using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Candidate.Handlers
{
    public class GetResumesQueryHandler : IQueryHandler<GetResumesQuery, OperationResult<IList<ResumeListItemDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetResumesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult<IList<ResumeListItemDto>>> HandleAsync(GetResumesQuery query, CancellationToken cancellationToken = default)
        {
            var candidateId = await _unitOfWork.Candidates
                .Where(x => x.UserId == query.CurrentUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!candidateId.HasValue)
            {
                return OperationResult<IList<ResumeListItemDto>>.Failure("Candidato no encontrado.");
            }

            var resumes = await _unitOfWork.Resumes
                .Where(x => x.CandidateId == candidateId.Value)
                .OrderByDescending(x => x.IsPreferred)
                .ThenByDescending(x => x.UploadedDate)
                .Select(x => new ResumeListItemDto(
                    x.Id,
                    x.PublicId,
                    x.FileName,
                    x.FilePath,
                    x.UploadedDate,
                    x.IsPreferred ?? false,
                    GetFileSizeLabel(x.FileSizeBytes)))
                .ToListAsync(cancellationToken);

            return OperationResult<IList<ResumeListItemDto>>.Success(resumes);
        }

        private static string GetFileSizeLabel(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            var kb = bytes / 1024d;
            if (kb < 1024) return $"{kb:F1} KB";
            return $"{kb / 1024d:F2} MB";
        }
    }
}
