using Core.Entities.Common;

namespace Core.Entities
{
    public class Candidate : AuditableBaseEntity
    {
        public int UserId { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual ICollection<Resume> Resumes { get; set; } = new List<Resume>();
        public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
        public virtual ICollection<RecruiterRating> RecruiterRatings { get; set; } = new List<RecruiterRating>();
        public virtual ICollection<RecruiterFollow> RecruiterFollows { get; set; } = new List<RecruiterFollow>();
    }
}
