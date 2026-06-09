using Core.Entities.Common;
using Core.Enums;

namespace Core.Entities
{
    public class JobOffer : AuditableBaseEntity
    {
        public int RecruiterId { get; set; }
        public int? CategoryId { get; set; }
        public string JobTitle { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public CurrencyCode Currency { get; set; }
        public decimal? Salary { get; set; }
        public WorkMode WorkMode { get; set; }
        public CountryCode Country { get; set; }

        public virtual Recruiter? Recruiter { get; set; }
        public virtual Category? Category { get; set; }
        public virtual ICollection<JobOfferSkill> JobOfferSkills { get; set; } = new List<JobOfferSkill>();
        public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    }
}
