using Application.Abstractions.Persistence;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Candidate.Handlers;

public class GetResumeFileQueryHandler : IQueryHandler<GetResumeFileQuery, ResumeFileDto?>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetResumeFileQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResumeFileDto?> HandleAsync(GetResumeFileQuery query, CancellationToken cancellationToken = default)
    {
        var resume = await _unitOfWork.Resumes
            .Include(x => x.Candidate)
            .FirstOrDefaultAsync(x => x.PublicId == query.ResumePublicId, cancellationToken);

        if (resume is null)
        {
            return null;
        }

        if (query.RequestingUserRole == "Candidate")
        {
            // Candidate may only access their own resumes
            if (resume.Candidate.UserId != query.RequestingUserId)
            {
                return null;
            }
        }
        else if (query.RequestingUserRole == "Recruiter")
        {
            // Recruiter may access resumes submitted to their offers
            var recruiterId = await _unitOfWork.Recruiters
                .Where(x => x.UserId == query.RequestingUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!recruiterId.HasValue)
            {
                return null;
            }

            var hasAccess = await _unitOfWork.JobApplications
                .AnyAsync(x =>
                    x.ResumeId == resume.Id &&
                    x.JobOffer.RecruiterId == recruiterId.Value,
                    cancellationToken);

            if (!hasAccess)
            {
                return null;
            }
        }
        else
        {
            return null;
        }

        return new ResumeFileDto(resume.FilePath, resume.FileName, resume.ContentType);
    }
}
