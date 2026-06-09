using Core.Entities.Common;

namespace Core.Entities
{
    public class User : AuditableBaseEntity
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public string PasswordHash { get; set; } = null!;
        public string Role { get; set; } = null!;
        public DateOnly RegisterDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
        public bool IsEmailVerified { get; set; }
        public DateTime? EmailVerifiedAtUtc { get; set; }
        public string? EmailVerificationCodeHash { get; set; }
        public DateTime? EmailVerificationCodeExpiresAtUtc { get; set; }
        public int EmailVerificationAttempts { get; set; }
        public DateTime? EmailVerificationLastSentAtUtc { get; set; }
        public string? ProfilePhotoPath { get; set; }
        public string? Bio { get; set; }
        public string? PasswordResetTokenHash { get; set; }
        public DateTime? PasswordResetTokenExpiresAtUtc { get; set; }

        public virtual Recruiter? Recruiter { get; set; }
        public virtual Candidate? Candidate { get; set; }
        public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
