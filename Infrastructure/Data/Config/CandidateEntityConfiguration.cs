using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class CandidateEntityConfiguration : IEntityTypeConfiguration<Candidate>
    {
        public void Configure(EntityTypeBuilder<Candidate> builder)
        {
            builder.ToTable("Candidate");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Phone).HasMaxLength(20);
            builder.Property(c => c.Address).HasMaxLength(200);

            builder.HasMany(c => c.Resumes)
                   .WithOne(r => r.Candidate)
                   .HasForeignKey(r => r.CandidateId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.JobApplications)
                   .WithOne(ja => ja.Candidate)
                   .HasForeignKey(ja => ja.CandidateId)
                   .OnDelete(DeleteBehavior.Restrict);

                 builder.HasMany(c => c.RecruiterRatings)
                     .WithOne(rr => rr.Candidate)
                     .HasForeignKey(rr => rr.CandidateId)
                     .OnDelete(DeleteBehavior.Cascade);

                 builder.HasMany(c => c.RecruiterFollows)
                     .WithOne(rf => rf.Candidate)
                     .HasForeignKey(rf => rf.CandidateId)
                     .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
