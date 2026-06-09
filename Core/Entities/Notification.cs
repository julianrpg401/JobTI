using Core.Entities.Common;
using Core.Enums;

namespace Core.Entities
{
    public class Notification : AuditableBaseEntity
    {
        public int UserId { get; set; }
        public int? JobApplicationId { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; } = null!;
        public string Message { get; set; } = null!;
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual JobApplication? JobApplication { get; set; }
    }
}