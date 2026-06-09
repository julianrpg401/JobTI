using Application.Abstractions.Auth;
using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Entities;
using Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Offers.Handlers
{
    public class ApplyToOfferCommandHandler : ICommandHandler<ApplyToOfferCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailVerificationService _emailService;
        private readonly ILogger<ApplyToOfferCommandHandler> _logger;

        public ApplyToOfferCommandHandler(
            IUnitOfWork unitOfWork,
            IEmailVerificationService emailService,
            ILogger<ApplyToOfferCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<OperationResult> HandleAsync(ApplyToOfferCommand command, CancellationToken cancellationToken = default)
        {
            var candidate = await _unitOfWork.Candidates
                .FirstOrDefaultAsync(x => x.UserId == command.CandidateUserId, cancellationToken);
            if (candidate is null)
            {
                return OperationResult.Failure("Candidato no encontrado.");
            }

            var offer = await _unitOfWork.JobOffers
                .Include(x => x.Recruiter)
                    .ThenInclude(x => x!.User)
                .FirstOrDefaultAsync(x => x.PublicId == command.OfferPublicId, cancellationToken);

            if (offer is null)
            {
                return OperationResult.Failure("La oferta ya no esta disponible.");
            }

            var resume = await _unitOfWork.Resumes
                .FirstOrDefaultAsync(x => x.PublicId == command.ResumePublicId && x.CandidateId == candidate.Id, cancellationToken);

            if (resume is null)
            {
                return OperationResult.Failure("El CV seleccionado no es valido.");
            }

            var existsApplication = await _unitOfWork.JobApplications
                .AnyAsync(x => x.JobOfferId == offer.Id && x.CandidateId == candidate.Id, cancellationToken);

            if (existsApplication)
            {
                return OperationResult.Failure("Ya te postulaste a esta vacante.");
            }

            var application = new JobApplication
            {
                JobOfferId = offer.Id,
                CandidateId = candidate.Id,
                ResumeId = resume.Id,
                AppliedAt = DateOnly.FromDateTime(DateTime.UtcNow),
                Status = ApplicationStatus.Applied,
                StatusChangedAt = DateTime.UtcNow
            };

            _unitOfWork.Add(application);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _unitOfWork.Add(new ApplicationStatusHistory
            {
                JobApplicationId = application.Id,
                Status = ApplicationStatus.Applied,
                ChangedAt = DateTime.UtcNow,
                IsSystemChange = true,
                Notes = "Postulacion creada por candidato."
            });

            _unitOfWork.Add(new Notification
            {
                UserId = candidate.UserId,
                JobApplicationId = application.Id,
                Type = NotificationType.System,
                Title = "Postulacion enviada",
                Message = $"Tu postulacion para '{offer.JobTitle}' fue registrada correctamente."
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Best-effort: send email to recruiter; do not fail the operation if email fails
            if (offer.Recruiter?.User is not null)
            {
                var candidateUser = await _unitOfWork.Users
                    .Where(u => u.Id == candidate.UserId)
                    .Select(u => new { u.FirstName, u.LastName })
                    .FirstOrDefaultAsync(cancellationToken);

                if (candidateUser is not null)
                {
                    try
                    {
                        var recruiterName = $"{offer.Recruiter.User.FirstName} {offer.Recruiter.User.LastName}".Trim();
                        var candidateName = $"{candidateUser.FirstName} {candidateUser.LastName}".Trim();
                        await _emailService.SendApplicationReceivedAsync(
                            offer.Recruiter.User.Email,
                            recruiterName,
                            candidateName,
                            offer.JobTitle,
                            cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "No se pudo enviar email al reclutador para la oferta {OfferId}.", offer.Id);
                    }
                }
            }

            return OperationResult.Success();
        }
    }
}
