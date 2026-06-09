using Core.Entities;
using Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class JobOfferEntityConfiguration : IEntityTypeConfiguration<JobOffer>
    {
        public void Configure(EntityTypeBuilder<JobOffer> builder)
        {
                     builder.ToTable("JobOffer", tableBuilder =>
                     {
                            tableBuilder.HasCheckConstraint("CK_JobOffer_DateRange", "[StartDate] <= [EndDate]");
                     });
            builder.HasKey(jo => jo.Id);
            builder.Property(jo => jo.JobTitle).IsRequired().HasMaxLength(100);
            builder.Property(jo => jo.Description).IsRequired();
            builder.Property(jo => jo.Salary).HasColumnType("decimal(10,2)");
                     builder.Property(jo => jo.WorkMode)
                               .IsRequired()
                               .HasConversion<string>()
                               .HasMaxLength(20);
            builder.Property(jo => jo.Currency)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(10);
            builder.Property(jo => jo.Country)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(10);

            builder.HasOne(jo => jo.Recruiter)
                   .WithMany(r => r.JobOffers)
                   .HasForeignKey(jo => jo.RecruiterId)
                   .IsRequired()
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(jo => jo.Category)
                   .WithMany(c => c.JobOffers)
                   .HasForeignKey(jo => jo.CategoryId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.HasMany(jo => jo.JobOfferSkills)
                   .WithOne(jos => jos.JobOffer)
                   .HasForeignKey(jos => jos.JobOfferId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(jo => jo.JobApplications)
                   .WithOne(ja => ja.JobOffer)
                   .HasForeignKey(ja => ja.JobOfferId)
                   .OnDelete(DeleteBehavior.Cascade);

                     builder.HasIndex(jo => new { jo.RecruiterId, jo.EndDate });
        }
    }
}
