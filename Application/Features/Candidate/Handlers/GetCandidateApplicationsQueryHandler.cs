using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Candidate.Handlers
{
    public class GetCandidateApplicationsQueryHandler : IQueryHandler<GetCandidateApplicationsQuery, IList<CandidateApplicationDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetCandidateApplicationsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IList<CandidateApplicationDto>> HandleAsync(GetCandidateApplicationsQuery query, CancellationToken cancellationToken = default)
        {
            var candidateId = await _unitOfWork.Candidates
                .Where(x => x.UserId == query.CurrentUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!candidateId.HasValue)
            {
                return new List<CandidateApplicationDto>();
            }

            var applications = await _unitOfWork.JobApplications
                .Where(x => x.CandidateId == candidateId.Value)
                .Include(x => x.JobOffer)
                    .ThenInclude(x => x.Recruiter)
                        .ThenInclude(x => x!.User)
                .Include(x => x.JobOffer)
                    .ThenInclude(x => x.JobOfferSkills)
                        .ThenInclude(x => x.Skill)
                .Include(x => x.Resume)
                .Include(x => x.ApplicationStatusHistories)
                .OrderByDescending(x => x.Created)
                .ToListAsync(cancellationToken);

            return applications.Select(x =>
            {
                var recruiterName = x.JobOffer.Recruiter?.User is null
                    ? "Recruiter"
                    : $"{x.JobOffer.Recruiter.User.FirstName} {x.JobOffer.Recruiter.User.LastName}".Trim();

                var skills = x.JobOffer.JobOfferSkills
                    .Select(s => s.Skill.Name)
                    .ToList();

                var history = x.ApplicationStatusHistories
                    .OrderByDescending(h => h.ChangedAt)
                    .Select(h => new CandidateStatusHistoryDto(h.Status, h.ChangedAt))
                    .ToList();

                return new CandidateApplicationDto(
                    x.JobOfferId,
                    x.JobOffer.PublicId,
                    x.JobOffer.JobTitle,
                    recruiterName,
                    x.Status,
                    x.AppliedAt,
                    x.StatusChangedAt,
                    x.Resume.FileName,
                    x.Resume.PublicId,
                    WorkModeHelper.GetLabel(x.JobOffer.WorkMode),
                    SalaryHelper.GetLabel(x.JobOffer.Salary, x.JobOffer.Currency),
                    skills,
                    x.JobOffer.EndDate.ToString("dd/MM/yyyy"),
                    x.JobOffer.Description,
                    history);
            }).ToList();
        }
    }
}
