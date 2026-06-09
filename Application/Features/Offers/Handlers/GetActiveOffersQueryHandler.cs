using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Offers.Handlers
{
    public class GetActiveOffersQueryHandler : IQueryHandler<GetActiveOffersQuery, PagedOffersResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetActiveOffersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedOffersResult> HandleAsync(GetActiveOffersQuery query, CancellationToken cancellationToken = default)
        {
            var pageSize = Math.Clamp(query.PageSize, 1, 50);
            var page = Math.Max(1, query.Page);

            int? candidateId = null;
            if (query.IsCandidate && query.CurrentUserId.HasValue)
            {
                candidateId = await _unitOfWork.Candidates
                    .Where(x => x.UserId == query.CurrentUserId.Value)
                    .Select(x => (int?)x.Id)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var offersQuery = _unitOfWork.JobOffers
                .Where(x => x.EndDate >= DateOnly.FromDateTime(DateTime.Today));

            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
            {
                var term = query.SearchTerm.Trim().ToLower();
                offersQuery = offersQuery.Where(x =>
                    x.JobTitle.ToLower().Contains(term) ||
                    x.Description.ToLower().Contains(term) ||
                    x.JobOfferSkills.Any(s => s.Skill.Name.ToLower().Contains(term)));
            }

            if (query.WorkMode.HasValue)
            {
                offersQuery = offersQuery.Where(x => x.WorkMode == query.WorkMode.Value);
            }

            var totalCount = await offersQuery.CountAsync(cancellationToken);

            var offers = await offersQuery
                .Include(x => x.Recruiter)
                    .ThenInclude(x => x!.User)
                .Include(x => x.JobOfferSkills)
                    .ThenInclude(x => x.Skill)
                .OrderByDescending(x => x.Created)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var applicationStatuses = new Dictionary<int, ApplicationStatus>();
            if (candidateId.HasValue)
            {
                applicationStatuses = await _unitOfWork.JobApplications
                    .Where(x => x.CandidateId == candidateId.Value)
                    .Select(x => new { x.JobOfferId, x.Status })
                    .ToDictionaryAsync(x => x.JobOfferId, x => x.Status, cancellationToken);
            }

            var items = offers.Select(x =>
            {
                var recruiterName = x.Recruiter?.User is null
                    ? "Recruiter"
                    : $"{x.Recruiter.User.FirstName} {x.Recruiter.User.LastName}".Trim();

                var descriptionPreview = x.Description.Length > 140 ? $"{x.Description[..140]}..." : x.Description;
                var skills = x.JobOfferSkills.Select(s => s.Skill.Name).OrderBy(n => n).ToList();

                var hasApplied = applicationStatuses.ContainsKey(x.Id);
                applicationStatuses.TryGetValue(x.Id, out var appStatus);

                return new OfferCardDto(
                    x.Id,
                    x.PublicId,
                    x.JobTitle,
                    recruiterName,
                    descriptionPreview,
                    WorkModeHelper.GetLabel(x.WorkMode),
                    x.EndDate,
                    SalaryHelper.GetLabel(x.Salary, x.Currency),
                    hasApplied,
                    skills,
                    hasApplied ? appStatus : null);
            }).ToList();

            return new PagedOffersResult(items, totalCount, page, pageSize);
        }
    }
}
