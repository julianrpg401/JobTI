using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Application.Services;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recruiter.Handlers
{
    public class GetRecruiterApplicationsQueryHandler : IQueryHandler<GetRecruiterApplicationsQuery, RecruiterApplicationsPageDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJobApplicationWorkflowService _workflowService;

        public GetRecruiterApplicationsQueryHandler(IUnitOfWork unitOfWork, IJobApplicationWorkflowService workflowService)
        {
            _unitOfWork = unitOfWork;
            _workflowService = workflowService;
        }

        public async Task<RecruiterApplicationsPageDto> HandleAsync(GetRecruiterApplicationsQuery query, CancellationToken cancellationToken = default)
        {
            var recruiterId = await _unitOfWork.Recruiters
                .Where(x => x.UserId == query.RecruiterUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!recruiterId.HasValue)
            {
                return new RecruiterApplicationsPageDto(new List<RecruiterOfferOptionDto>(), new List<RecruiterApplicationDto>());
            }

            var offerOptions = await _unitOfWork.JobOffers
                .Where(x => x.RecruiterId == recruiterId.Value)
                .OrderByDescending(x => x.Created)
                .Select(x => new RecruiterOfferOptionDto(x.Id, x.PublicId, x.JobTitle))
                .ToListAsync(cancellationToken);

            var applicationsQuery = _unitOfWork.JobApplications
                .Where(x => x.JobOffer.RecruiterId == recruiterId.Value)
                .Include(x => x.JobOffer)
                .Include(x => x.Candidate)
                    .ThenInclude(x => x.User)
                .Include(x => x.Resume)
                .AsQueryable();

            if (query.OfferPublicId.HasValue)
            {
                applicationsQuery = applicationsQuery.Where(x => x.JobOffer.PublicId == query.OfferPublicId.Value);
            }

            var applications = await applicationsQuery
                .OrderByDescending(x => x.Created)
                .ToListAsync(cancellationToken);

            var rows = applications.Select(x =>
            {
                var nextStatuses = Enum.GetValues<Core.Enums.ApplicationStatus>()
                    .Where(next => _workflowService.CanTransition(x.Status, next))
                    .ToList();

                return new RecruiterApplicationDto(
                    x.Id,
                    x.PublicId,
                    x.JobOffer.JobTitle,
                    $"{x.Candidate.User.FirstName} {x.Candidate.User.LastName}".Trim(),
                    x.Candidate.User.Email,
                    x.Candidate.Phone,
                    x.Resume.FileName,
                    x.Resume.PublicId,
                    x.AppliedAt,
                    x.Status,
                    _workflowService.CanRecruiterViewCandidateContact(x),
                    nextStatuses);
            }).ToList();

            return new RecruiterApplicationsPageDto(offerOptions, rows);
        }
    }
}
