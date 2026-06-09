using Core.Entities.Common;

namespace Core.Entities
{
    public class JobOfferSkill : AuditableBaseEntity
    {
        public int JobOfferId { get; set; }
        public int SkillId { get; set; }

        public virtual Skill Skill { get; set; } = null!;
        public virtual JobOffer JobOffer { get; set; } = null!;
    }
}
