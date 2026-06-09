using Application.Abstractions.Persistence;
using Core.Entities;

namespace Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<User> Users => _context.Users;
        public IQueryable<Candidate> Candidates => _context.Candidates;
        public IQueryable<Recruiter> Recruiters => _context.Recruiters;
        public IQueryable<JobOffer> JobOffers => _context.JobOffers;
        public IQueryable<JobApplication> JobApplications => _context.JobApplications;
        public IQueryable<ApplicationStatusHistory> ApplicationStatusHistories => _context.ApplicationStatusHistories;
        public IQueryable<Notification> Notifications => _context.Notifications;
        public IQueryable<Resume> Resumes => _context.Resumes;
        public IQueryable<Skill> Skills => _context.Skills;
        public IQueryable<JobOfferSkill> JobOfferSkills => _context.JobOfferSkills;

        public void Add<TEntity>(TEntity entity) where TEntity : class
        {
            _context.Set<TEntity>().Add(entity);
        }

        public void AddRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class
        {
            _context.Set<TEntity>().AddRange(entities);
        }

        public void Remove<TEntity>(TEntity entity) where TEntity : class
        {
            _context.Set<TEntity>().Remove(entity);
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
