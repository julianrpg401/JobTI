using Application.CQRS;
using Application.Common;
using Core.Enums;

namespace Application.Features.Offers
{
    public class GetActiveOffersQuery : IQuery<PagedOffersResult>
    {
        public int? CurrentUserId { get; set; }
        public bool IsCandidate { get; set; }
        public string? SearchTerm { get; set; }
        public WorkMode? WorkMode { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    public class GetOfferDetailsQuery : IQuery<OfferDetailsPageDto>
    {
        public Guid OfferPublicId { get; set; }
        public int CandidateUserId { get; set; }
    }

    public class ApplyToOfferCommand : ICommand<OperationResult>
    {
        public Guid OfferPublicId { get; set; }
        public int CandidateUserId { get; set; }
        public Guid ResumePublicId { get; set; }
    }

    public record OfferCardDto(
        int Id,
        Guid PublicId,
        string JobTitle,
        string RecruiterName,
        string DescriptionPreview,
        string WorkModeLabel,
        DateOnly EndDate,
        string SalaryLabel,
        bool HasApplied,
        IList<string> Skills,
        ApplicationStatus? ApplicationStatus = null);

    public record OfferDetailsDto(
        int Id,
        string JobTitle,
        string Description,
        string RecruiterName,
        string WorkModeLabel,
        string SalaryLabel,
        DateOnly StartDate,
        DateOnly EndDate,
        CountryCode Country,
        IList<string> Skills);

    public record CandidateResumeOptionDto(int Id, Guid PublicId, string FileName, bool IsPreferred);

    public record OfferDetailsPageDto(
        OfferDetailsDto? Offer,
        IList<CandidateResumeOptionDto> CandidateResumes,
        bool AlreadyApplied);

    public record PagedOffersResult(
        IList<OfferCardDto> Items,
        int TotalCount,
        int Page,
        int PageSize)
    {
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }

}
