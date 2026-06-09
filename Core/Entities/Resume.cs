using Core.Entities.Common;

namespace Core.Entities
{
    public class Resume : AuditableBaseEntity
    {
        public int CandidateId { get; set; }
        public string FileName { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public string ContentType { get; set; } = "application/pdf";
        public long FileSizeBytes { get; set; }
        public DateOnly UploadedDate { get; set; }
        public bool? IsPreferred { get; set; }

        public virtual Candidate Candidate { get; set; } = null!;
        public virtual ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    }
}
