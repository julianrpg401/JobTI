using Core.Entities.Common;

namespace Core.Entities
{
    public class Category : AuditableBaseEntity
    {
        public string Name { get; set; } = null!;

        public virtual ICollection<JobOffer> JobOffers { get; set; } = new List<JobOffer>();
    }
}
