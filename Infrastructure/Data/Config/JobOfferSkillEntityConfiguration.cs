using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class JobOfferSkillEntityConfiguration : IEntityTypeConfiguration<JobOfferSkill>
    {
        public void Configure(EntityTypeBuilder<JobOfferSkill> builder)
        {
            builder.ToTable("JobOfferSkill");
            builder.HasKey(jos => jos.Id);
            builder.HasIndex(jos => new { jos.JobOfferId, jos.SkillId }).IsUnique();
        }
    }
}
