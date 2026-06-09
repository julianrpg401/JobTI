using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Candidate> Candidates => Set<Candidate>();
        public DbSet<Recruiter> Recruiters => Set<Recruiter>();
        public DbSet<JobOffer> JobOffers => Set<JobOffer>();
        public DbSet<JobApplication> JobApplications => Set<JobApplication>();
        public DbSet<ApplicationStatusHistory> ApplicationStatusHistories => Set<ApplicationStatusHistory>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Resume> Resumes => Set<Resume>();
        public DbSet<Skill> Skills => Set<Skill>();
        public DbSet<JobOfferSkill> JobOfferSkills => Set<JobOfferSkill>();
        public DbSet<RecruiterRating> RecruiterRatings => Set<RecruiterRating>();
        public DbSet<RecruiterFollow> RecruiterFollows => Set<RecruiterFollow>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}

