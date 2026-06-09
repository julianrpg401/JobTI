using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Application.Services;
using Core.Entities;
using Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recruiter.Handlers
{
    public class ChangeStatusCommandHandler : ICommandHandler<ChangeStatusCommand, OperationResult<Guid>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJobApplicationWorkflowService _workflowService;

        public ChangeStatusCommandHandler(IUnitOfWork unitOfWork, IJobApplicationWorkflowService workflowService)
        {
            _unitOfWork = unitOfWork;
            _workflowService = workflowService;
        }

        public async Task<OperationResult<Guid>> HandleAsync(ChangeStatusCommand command, CancellationToken cancellationToken = default)
        {
            var recruiterId = await _unitOfWork.Recruiters
                .Where(x => x.UserId == command.RecruiterUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!recruiterId.HasValue)
            {
                return OperationResult<Guid>.Failure("Reclutador no encontrado.");
            }

            var application = await _unitOfWork.JobApplications
                .Include(x => x.JobOffer)
                .Include(x => x.Candidate)
                    .ThenInclude(x => x.User)
                .FirstOrDefaultAsync(x => x.PublicId == command.ApplicationPublicId, cancellationToken);

            if (application is null || application.JobOffer.RecruiterId != recruiterId.Value)
            {
                return OperationResult<Guid>.Failure("No se encontro la postulación seleccionada.");
            }

            if (!_workflowService.TryApplyStatus(application, command.NextStatus, DateTime.UtcNow, out var validationError))
            {
                return OperationResult<Guid>.Failure(validationError ?? "No fue posible actualizar el estado.");
            }

            _unitOfWork.Add(new ApplicationStatusHistory
            {
                JobApplicationId = application.Id,
                Status = application.Status,
                ChangedAt = DateTime.UtcNow,
                IsSystemChange = false,
                Notes = "Actualizacion manual por reclutador."
            });

            _unitOfWork.Add(new Notification
            {
                UserId = application.Candidate.UserId,
                JobApplicationId = application.Id,
                Type = GetNotificationType(application.Status),
                Title = "Cambio en estado de postulación",
                Message = $"Tu postulación ahora está en estado: {ApplicationStatusHelper.GetLabel(application.Status)}."
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult<Guid>.Success(application.JobOffer.PublicId);
        }

        private static NotificationType GetNotificationType(ApplicationStatus status) => status switch
        {
            ApplicationStatus.CvViewed => NotificationType.ApplicationCvViewed,
            ApplicationStatus.InProcess => NotificationType.ApplicationInProcess,
            ApplicationStatus.Interview => NotificationType.ApplicationInterview,
            ApplicationStatus.Finalist => NotificationType.ApplicationFinalist,
            ApplicationStatus.Discarded => NotificationType.ApplicationDiscarded,
            _ => NotificationType.System
        };
    }
}
