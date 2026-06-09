using Core.Entities.Common;

namespace Core.Entities
{
    public class RecruiterFollow : AuditableBaseEntity
    {
        public int CandidateId { get; set; }
        public int RecruiterId { get; set; }
        public DateOnly FollowedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

        public virtual Candidate Candidate { get; set; } = null!;
        public virtual Recruiter Recruiter { get; set; } = null!;
    }
}