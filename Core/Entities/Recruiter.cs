using Core.Entities.Common;

namespace Core.Entities
{
    public class Recruiter : AuditableBaseEntity
    {
        public int UserId { get; set; }
        public string? ProfilePhotoPath { get; set; }
        public string? Phone { get; set; }
        public decimal? AverageRating { get; set; }
        public int RatingCount { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();
        public virtual ICollection<RecruiterRating> Ratings { get; set; } = new List<RecruiterRating>();
        public virtual ICollection<RecruiterFollow> Followers { get; set; } = new List<RecruiterFollow>();
    }
}
