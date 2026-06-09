using Core.Entities.Common;

namespace Core.Entities
{
    public class RecruiterRating : AuditableBaseEntity
    {
        public int CandidateId { get; set; }
        public int RecruiterId { get; set; }
        public int JobApplicationId { get; set; }
        public int Score { get; set; }
        public string? Comment { get; set; }
        public DateOnly RatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

        public virtual Candidate Candidate { get; set; } = null!;
        public virtual Recruiter Recruiter { get; set; } = null!;
        public virtual JobApplication JobApplication { get; set; } = null!;
    }
}