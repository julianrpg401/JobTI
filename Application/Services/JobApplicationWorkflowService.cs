using Core.Entities;
using Core.Enums;

namespace Application.Services
{
    public class JobApplicationWorkflowService : IJobApplicationWorkflowService
    {
        private static readonly IReadOnlyDictionary<ApplicationStatus, ApplicationStatus[]> AllowedTransitions =
            new Dictionary<ApplicationStatus, ApplicationStatus[]>
            {
                [ApplicationStatus.Applied] = new[] { ApplicationStatus.CvViewed },
                [ApplicationStatus.CvViewed] = new[] { ApplicationStatus.InProcess },
                [ApplicationStatus.InProcess] = new[] { ApplicationStatus.Interview, ApplicationStatus.Finalist, ApplicationStatus.Discarded },
                [ApplicationStatus.Interview] = new[] { ApplicationStatus.Finalist, ApplicationStatus.Discarded },
                [ApplicationStatus.Finalist] = Array.Empty<ApplicationStatus>(),
                [ApplicationStatus.Discarded] = Array.Empty<ApplicationStatus>()
            };

        public bool CanTransition(ApplicationStatus currentStatus, ApplicationStatus nextStatus)
        {
            if (!AllowedTransitions.TryGetValue(currentStatus, out var nextStatuses))
            {
                return false;
            }

            return nextStatuses.Contains(nextStatus);
        }

        public bool TryApplyStatus(JobApplication application, ApplicationStatus nextStatus, DateTime utcNow, out string? validationError)
        {
            validationError = null;

            if (application.Status == nextStatus)
            {
                validationError = "La postulación ya se encuentra en ese estado.";
                return false;
            }

            if (!CanTransition(application.Status, nextStatus))
            {
                validationError = $"Transición no permitida: {application.Status} -> {nextStatus}.";
                return false;
            }

            if (nextStatus == ApplicationStatus.InProcess && !application.CvViewedAt.HasValue)
            {
                validationError = "No se puede pasar a 'InProcess' sin haber marcado el CV como visto.";
                return false;
            }

            if (nextStatus == ApplicationStatus.CvViewed && !application.CvViewedAt.HasValue)
            {
                application.CvViewedAt = utcNow;
            }

            if (nextStatus is ApplicationStatus.InProcess or ApplicationStatus.Interview or ApplicationStatus.Finalist or ApplicationStatus.Discarded)
            {
                application.LastRecruiterActionAt = utcNow;
            }

            application.Status = nextStatus;
            application.StatusChangedAt = utcNow;

            return true;
        }

        public bool CanRecruiterViewCandidateContact(JobApplication application)
        {
            return application.CvViewedAt.HasValue &&
                   application.Status is ApplicationStatus.InProcess or ApplicationStatus.Interview or ApplicationStatus.Finalist;
        }

        public bool ShouldAutoDiscard(JobApplication application, DateTime utcNow, int discardAfterDays = 14)
        {
            if (application.Status != ApplicationStatus.InProcess)
            {
                return false;
            }

            return application.StatusChangedAt <= utcNow.AddDays(-discardAfterDays);
        }
    }
}