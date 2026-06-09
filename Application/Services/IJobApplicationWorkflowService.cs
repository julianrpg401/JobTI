using Core.Entities;
using Core.Enums;

namespace Application.Services
{
    public interface IJobApplicationWorkflowService
    {
        bool CanTransition(ApplicationStatus currentStatus, ApplicationStatus nextStatus);
        bool TryApplyStatus(JobApplication application, ApplicationStatus nextStatus, DateTime utcNow, out string? validationError);
        bool CanRecruiterViewCandidateContact(JobApplication application);
        bool ShouldAutoDiscard(JobApplication application, DateTime utcNow, int discardAfterDays = 14);
    }
}