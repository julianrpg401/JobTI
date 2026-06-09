using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class SkillEntityConfiguration : IEntityTypeConfiguration<Skill>
    {
        public void Configure(EntityTypeBuilder<Skill> builder)
        {
            builder.ToTable("Skill");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Name).IsRequired().HasMaxLength(100);
                 builder.HasIndex(s => s.Name).IsUnique();

            builder.HasMany(s => s.JobOfferSkills)
                   .WithOne(jos => jos.Skill)
                   .HasForeignKey(jos => jos.SkillId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
