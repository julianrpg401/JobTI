using Application.CQRS;
using Application.Common;
using Core.Enums;

namespace Application.Features.Candidate
{
    public class GetResumesQuery : IQuery<OperationResult<IList<ResumeListItemDto>>>
    {
        public int CurrentUserId { get; set; }
    }

    public class GetResumeFileQuery : IQuery<ResumeFileDto?>
    {
        public Guid ResumePublicId { get; set; }
        public int RequestingUserId { get; set; }
        public string RequestingUserRole { get; set; } = string.Empty;
    }

    public class SetPreferredResumeCommand : ICommand<OperationResult>
    {
        public int CurrentUserId { get; set; }
        public Guid ResumePublicId { get; set; }
    }

    public class DeleteResumeCommand : ICommand<OperationResult<string>>
    {
        public int CurrentUserId { get; set; }
        public Guid ResumePublicId { get; set; }
    }

    public class GetCandidateApplicationsQuery : IQuery<IList<CandidateApplicationDto>>
    {
        public int CurrentUserId { get; set; }
    }

    public class UploadResumeCommand : ICommand<OperationResult>
    {
        public int CurrentUserId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string StoredPath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public bool IsPreferred { get; set; }
    }

    public record ResumeListItemDto(
        int Id,
        Guid PublicId,
        string FileName,
        string FilePath,
        DateOnly UploadedDate,
        bool IsPreferred,
        string FileSizeLabel);

    public record ResumeFileDto(string PhysicalPath, string FileName, string ContentType);

    public record CandidateStatusHistoryDto(ApplicationStatus Status, DateTime ChangedAt);

    public record CandidateApplicationDto(
        int JobOfferId,
        Guid JobOfferPublicId,
        string JobTitle,
        string RecruiterName,
        ApplicationStatus Status,
        DateOnly AppliedAt,
        DateTime LastStatusChanged,
        string ResumeName,
        Guid ResumePublicId,
        string WorkModeLabel,
        string SalaryLabel,
        IList<string> Skills,
        string OfferEndDate,
        string OfferDescription,
        IList<CandidateStatusHistoryDto> History);

}
