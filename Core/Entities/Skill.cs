using Core.Entities.Common;

namespace Core.Entities
{
    public class Skill : AuditableBaseEntity
    {
        public string Name { get; set; } = null!;

        public virtual ICollection<JobOfferSkill> JobOfferSkills { get; set; } = new List<JobOfferSkill>();
    }
}
