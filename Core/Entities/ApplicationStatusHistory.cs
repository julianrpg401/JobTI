using Core.Entities.Common;
using Core.Enums;

namespace Core.Entities
{
    public class ApplicationStatusHistory : AuditableBaseEntity
    {
        public int JobApplicationId { get; set; }
        public ApplicationStatus Status { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
        public bool IsSystemChange { get; set; }
        public string? Notes { get; set; }

        public virtual JobApplication JobApplication { get; set; } = null!;
    }
}