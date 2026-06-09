using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Config
{
    internal class RecruiterFollowEntityConfiguration : IEntityTypeConfiguration<RecruiterFollow>
    {
        public void Configure(EntityTypeBuilder<RecruiterFollow> builder)
        {
            builder.ToTable("RecruiterFollow");
            builder.HasKey(rf => rf.Id);
            builder.HasIndex(rf => new { rf.CandidateId, rf.RecruiterId }).IsUnique();
            builder.HasIndex(rf => rf.RecruiterId);
        }
    }
}