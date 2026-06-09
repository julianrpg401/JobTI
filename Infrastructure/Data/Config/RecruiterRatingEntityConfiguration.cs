using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class RecruiterRatingEntityConfiguration : IEntityTypeConfiguration<RecruiterRating>
    {
        public void Configure(EntityTypeBuilder<RecruiterRating> builder)
        {
            builder.ToTable("RecruiterRating", tableBuilder =>
            {
                tableBuilder.HasCheckConstraint("CK_RecruiterRating_Score", "[Score] BETWEEN 1 AND 10");
            });

            builder.HasKey(rr => rr.Id);
            builder.Property(rr => rr.Comment).HasMaxLength(500);
            builder.HasIndex(rr => new { rr.CandidateId, rr.RecruiterId, rr.JobApplicationId }).IsUnique();
            builder.HasIndex(rr => rr.RecruiterId);
        }
    }
}