using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recruiter.Handlers
{
    public class GetRecruiterOffersQueryHandler : IQueryHandler<GetRecruiterOffersQuery, IList<RecruiterOfferDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetRecruiterOffersQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IList<RecruiterOfferDto>> HandleAsync(GetRecruiterOffersQuery query, CancellationToken cancellationToken = default)
        {
            var recruiterId = await _unitOfWork.Recruiters
                .Where(x => x.UserId == query.RecruiterUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!recruiterId.HasValue)
            {
                return new List<RecruiterOfferDto>();
            }

            var offers = await _unitOfWork.JobOffers
                .Where(x => x.RecruiterId == recruiterId.Value)
                .Include(x => x.JobOfferSkills)
                    .ThenInclude(x => x.Skill)
                .Include(x => x.JobApplications)
                .OrderByDescending(x => x.Created)
                .ToListAsync(cancellationToken);

            return offers.Select(x =>
                new RecruiterOfferDto(
                    x.Id,
                    x.PublicId,
                    x.JobTitle,
                    WorkModeHelper.GetLabel(x.WorkMode),
                    SalaryHelper.GetLabel(x.Salary, x.Currency),
                    x.StartDate,
                    x.EndDate,
                    x.Country.ToString(),
                    x.Description,
                    x.JobApplications.Count,
                    x.JobOfferSkills.Select(s => s.Skill.Name).OrderBy(n => n).ToList()))
                .ToList();
        }
    }
}
