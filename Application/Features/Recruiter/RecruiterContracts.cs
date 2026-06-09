using Application.CQRS;
using Application.Common;
using Core.Enums;

namespace Application.Features.Recruiter
{
    public class GetRecruiterOffersQuery : IQuery<IList<RecruiterOfferDto>>
    {
        public int RecruiterUserId { get; set; }
    }

    public class GetRecruiterApplicationsQuery : IQuery<RecruiterApplicationsPageDto>
    {
        public int RecruiterUserId { get; set; }
        public Guid? OfferPublicId { get; set; }
    }

    public class ChangeStatusCommand : ICommand<OperationResult<Guid>>
    {
        public int RecruiterUserId { get; set; }
        public Guid ApplicationPublicId { get; set; }
        public ApplicationStatus NextStatus { get; set; }
    }

    public class DeleteOfferCommand : ICommand<OperationResult>
    {
        public int RecruiterUserId { get; set; }
        public Guid OfferPublicId { get; set; }
    }

    public class CreateOfferCommand : ICommand<OperationResult>
    {
        public int RecruiterUserId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public CurrencyCode Currency { get; set; } = CurrencyCode.USD;
        public decimal? Salary { get; set; }
        public WorkMode WorkMode { get; set; } = WorkMode.Hybrid;
        public CountryCode Country { get; set; } = CountryCode.COL;
        public string SkillTags { get; set; } = string.Empty;
    }

    public record RecruiterOfferDto(
        int Id,
        Guid PublicId,
        string JobTitle,
        string WorkModeLabel,
        string SalaryLabel,
        DateOnly StartDate,
        DateOnly EndDate,
        string Country,
        string Description,
        int ApplicationCount,
        IList<string> Skills);

    public record RecruiterOfferOptionDto(int Id, Guid PublicId, string JobTitle);

    public record RecruiterApplicationDto(
        int Id,
        Guid PublicId,
        string OfferTitle,
        string CandidateName,
        string CandidateEmail,
        string? CandidatePhone,
        string ResumeName,
        Guid ResumePublicId,
        DateOnly AppliedAt,
        ApplicationStatus Status,
        bool CanViewContact,
        IList<ApplicationStatus> NextStatuses);

    public record RecruiterApplicationsPageDto(
        IList<RecruiterOfferOptionDto> OfferOptions,
        IList<RecruiterApplicationDto> Applications);

}
