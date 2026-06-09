using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class JobApplicationEntityConfiguration : IEntityTypeConfiguration<JobApplication>
    {
        public void Configure(EntityTypeBuilder<JobApplication> builder)
        {
            builder.ToTable("JobApplication");
            builder.HasKey(ja => ja.Id);

         builder.Property(ja => ja.Status)
             .IsRequired()
             .HasConversion<string>()
                 .HasMaxLength(20)
                 .HasDefaultValue(Core.Enums.ApplicationStatus.Applied);
             builder.Property(ja => ja.StatusChangedAt)
                 .IsRequired()
                 .HasDefaultValueSql("SYSUTCDATETIME()");
         builder.Property(ja => ja.LastRecruiterActionAt);
         builder.Property(ja => ja.CvViewedAt);

         builder.HasIndex(ja => new { ja.CandidateId, ja.JobOfferId }).IsUnique();
         builder.HasIndex(ja => new { ja.Status, ja.StatusChangedAt });

         builder.HasMany(ja => ja.ApplicationStatusHistories)
             .WithOne(ash => ash.JobApplication)
             .HasForeignKey(ash => ash.JobApplicationId)
             .OnDelete(DeleteBehavior.Cascade);

         builder.HasMany(ja => ja.Notifications)
             .WithOne(n => n.JobApplication)
             .HasForeignKey(n => n.JobApplicationId)
             .OnDelete(DeleteBehavior.SetNull);

         builder.HasMany(ja => ja.RecruiterRatings)
             .WithOne(rr => rr.JobApplication)
             .HasForeignKey(rr => rr.JobApplicationId)
             .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
