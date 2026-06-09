using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class ResumeEntityConfiguration : IEntityTypeConfiguration<Resume>
    {
        public void Configure(EntityTypeBuilder<Resume> builder)
        {
            builder.ToTable("Resume", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint("CK_Resume_PdfOnly", "[ContentType] = 'application/pdf'");
                tableBuilder.HasCheckConstraint("CK_Resume_FileSizeBytes", "[FileSizeBytes] > 0");
            });
            builder.HasKey(r => r.Id);
            builder.Property(r => r.FileName).IsRequired().HasMaxLength(255);
            builder.Property(r => r.FilePath).IsRequired().HasMaxLength(500);
                 builder.Property(r => r.ContentType)
                     .IsRequired()
                     .HasMaxLength(100)
                     .HasDefaultValue("application/pdf");
                 builder.Property(r => r.FileSizeBytes)
                     .IsRequired()
                     .HasDefaultValue(1L);
            builder.HasIndex(r => new { r.CandidateId, r.IsPreferred })
                   .HasFilter("[IsPreferred] = 1")
                   .IsUnique();

            builder.HasMany(r => r.JobApplications)
                   .WithOne(ja => ja.Resume)
                   .HasForeignKey(ja => ja.ResumeId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
