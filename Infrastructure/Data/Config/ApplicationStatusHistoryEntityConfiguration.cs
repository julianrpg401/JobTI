using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class ApplicationStatusHistoryEntityConfiguration : IEntityTypeConfiguration<ApplicationStatusHistory>
    {
        public void Configure(EntityTypeBuilder<ApplicationStatusHistory> builder)
        {
            builder.ToTable("ApplicationStatusHistory");
            builder.HasKey(ash => ash.Id);
            builder.Property(ash => ash.Status)
                   .IsRequired()
                   .HasConversion<string>()
                   .HasMaxLength(20);
            builder.Property(ash => ash.ChangedAt).IsRequired();
            builder.Property(ash => ash.Notes).HasMaxLength(500);

            builder.HasIndex(ash => new { ash.JobApplicationId, ash.ChangedAt });
        }
    }
}