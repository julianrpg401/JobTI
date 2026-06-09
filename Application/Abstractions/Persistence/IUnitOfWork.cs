using Core.Entities;

namespace Application.Abstractions.Persistence
{
    public interface IUnitOfWork
    {
        IQueryable<User> Users { get; }
        IQueryable<Candidate> Candidates { get; }
        IQueryable<Recruiter> Recruiters { get; }
        IQueryable<JobOffer> JobOffers { get; }
        IQueryable<JobApplication> JobApplications { get; }
        IQueryable<ApplicationStatusHistory> ApplicationStatusHistories { get; }
        IQueryable<Notification> Notifications { get; }
        IQueryable<Resume> Resumes { get; }
        IQueryable<Skill> Skills { get; }
        IQueryable<JobOfferSkill> JobOfferSkills { get; }

        void Add<TEntity>(TEntity entity) where TEntity : class;
        void AddRange<TEntity>(IEnumerable<TEntity> entities) where TEntity : class;
        void Remove<TEntity>(TEntity entity) where TEntity : class;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
