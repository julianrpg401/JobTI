using Application.Services;
using Core.Entities;
using Core.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services
{
    public class StaleInProcessDiscardService : BackgroundService
    {
        private static readonly TimeSpan CheckInterval = TimeSpan.FromHours(1);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<StaleInProcessDiscardService> _logger;

        public StaleInProcessDiscardService(IServiceScopeFactory scopeFactory, ILogger<StaleInProcessDiscardService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await DiscardStaleApplicationsAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    // Ignored when the host is shutting down.
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while executing stale in-process applications worker.");
                }

                await Task.Delay(CheckInterval, stoppingToken);
            }
        }

        private async Task DiscardStaleApplicationsAsync(CancellationToken cancellationToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var workflowService = scope.ServiceProvider.GetRequiredService<IJobApplicationWorkflowService>();

            var utcNow = DateTime.UtcNow;

            var staleApplications = await dbContext.JobApplications
                .Include(a => a.Candidate)
                .Where(a => a.Status == ApplicationStatus.InProcess && a.StatusChangedAt <= utcNow.AddDays(-14))
                .ToListAsync(cancellationToken);

            if (staleApplications.Count == 0)
            {
                return;
            }

            foreach (var application in staleApplications)
            {
                if (!workflowService.ShouldAutoDiscard(application, utcNow) ||
                    !workflowService.TryApplyStatus(application, ApplicationStatus.Discarded, utcNow, out _))
                {
                    continue;
                }

                application.ApplicationStatusHistories.Add(new ApplicationStatusHistory
                {
                    JobApplicationId = application.Id,
                    Status = ApplicationStatus.Discarded,
                    ChangedAt = utcNow,
                    IsSystemChange = true,
                    Notes = "Descartada automáticamente por 14 días sin avance en estado 'InProcess'."
                });

                dbContext.Notifications.Add(new Notification
                {
                    UserId = application.Candidate.UserId,
                    JobApplicationId = application.Id,
                    Type = NotificationType.ApplicationDiscarded,
                    Title = "Postulación descartada automáticamente",
                    Message = "La postulación fue descartada por no registrar avances en 14 días."
                });
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Auto-discard aplicado a {Count} postulaciones en proceso.", staleApplications.Count);
        }
    }
}