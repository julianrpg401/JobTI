using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Offers.Handlers
{
    public class GetOfferDetailsQueryHandler : IQueryHandler<GetOfferDetailsQuery, OfferDetailsPageDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetOfferDetailsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OfferDetailsPageDto> HandleAsync(GetOfferDetailsQuery query, CancellationToken cancellationToken = default)
        {
            var candidateId = await _unitOfWork.Candidates
                .Where(x => x.UserId == query.CandidateUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!candidateId.HasValue)
            {
                return new OfferDetailsPageDto(null, new List<CandidateResumeOptionDto>(), false);
            }

            var offer = await _unitOfWork.JobOffers
                .Include(x => x.Recruiter)
                    .ThenInclude(x => x!.User)
                .Include(x => x.JobOfferSkills)
                    .ThenInclude(x => x.Skill)
                .FirstOrDefaultAsync(x => x.PublicId == query.OfferPublicId, cancellationToken);

            OfferDetailsDto? dto = null;
            if (offer is not null)
            {
                var recruiterName = offer.Recruiter?.User is null
                    ? "Recruiter"
                    : $"{offer.Recruiter.User.FirstName} {offer.Recruiter.User.LastName}".Trim();

                dto = new OfferDetailsDto(
                    offer.Id,
                    offer.JobTitle,
                    offer.Description,
                    recruiterName,
                    WorkModeHelper.GetLabel(offer.WorkMode),
                    SalaryHelper.GetLabel(offer.Salary, offer.Currency),
                    offer.StartDate,
                    offer.EndDate,
                    offer.Country,
                    offer.JobOfferSkills.Select(x => x.Skill.Name).OrderBy(x => x).ToList());
            }

            var alreadyApplied = offer is not null && await _unitOfWork.JobApplications
                .AnyAsync(x => x.JobOfferId == offer.Id && x.CandidateId == candidateId.Value, cancellationToken);

            var resumes = await _unitOfWork.Resumes
                .Where(x => x.CandidateId == candidateId.Value)
                .OrderByDescending(x => x.IsPreferred)
                .ThenByDescending(x => x.UploadedDate)
                .Select(x => new CandidateResumeOptionDto(x.Id, x.PublicId, x.FileName, x.IsPreferred ?? false))
                .ToListAsync(cancellationToken);

            return new OfferDetailsPageDto(dto, resumes, alreadyApplied);
        }
    }
}
