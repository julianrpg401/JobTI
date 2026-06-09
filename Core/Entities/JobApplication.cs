using Core.Entities.Common;
using Core.Enums;

namespace Core.Entities
{
    public class JobApplication : AuditableBaseEntity
    {
        public int JobOfferId { get; set; }
        public int CandidateId { get; set; }
        public int ResumeId { get; set; }
        public DateOnly AppliedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
        public DateTime StatusChangedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastRecruiterActionAt { get; set; }
        public DateTime? CvViewedAt { get; set; }

        public virtual Candidate Candidate { get; set; } = null!;
        public virtual Resume Resume { get; set; } = null!;
        public virtual JobOffer JobOffer { get; set; } = null!;
        public virtual ICollection<ApplicationStatusHistory> ApplicationStatusHistories { get; set; } = new List<ApplicationStatusHistory>();
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public virtual ICollection<RecruiterRating> RecruiterRatings { get; set; } = new List<RecruiterRating>();
    }
}
