using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class RecruiterEntityConfiguration : IEntityTypeConfiguration<Recruiter>
    {
        public void Configure(EntityTypeBuilder<Recruiter> builder)
        {
            builder.ToTable("Recruiter");
            builder.HasKey(r => r.Id);
             builder.Property(r => r.ProfilePhotoPath).HasMaxLength(500);
             builder.Property(r => r.AverageRating).HasColumnType("decimal(4,2)");
             builder.Property(r => r.RatingCount).HasDefaultValue(0);

            builder.HasMany(r => r.JobOffers)
                   .WithOne(jo => jo.Recruiter)
                   .HasForeignKey(jo => jo.RecruiterId)
                   .OnDelete(DeleteBehavior.SetNull);

             builder.HasMany(r => r.Ratings)
                 .WithOne(rr => rr.Recruiter)
                 .HasForeignKey(rr => rr.RecruiterId)
                 .OnDelete(DeleteBehavior.Restrict);

             builder.HasMany(r => r.Followers)
                 .WithOne(rf => rf.Recruiter)
                 .HasForeignKey(rf => rf.RecruiterId)
                 .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
