using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Candidate.Handlers
{
    public class UploadResumeCommandHandler : ICommandHandler<UploadResumeCommand, OperationResult>
    {
        private const int MaxResumesPerCandidate = 3;

        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<UploadResumeCommand> _validator;

        public UploadResumeCommandHandler(IUnitOfWork unitOfWork, IValidator<UploadResumeCommand> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<OperationResult> HandleAsync(UploadResumeCommand command, CancellationToken cancellationToken = default)
        {
            var validation = await _validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
            {
                return OperationResult.Failure(validation.Errors[0].ErrorMessage);
            }

            var candidateId = await _unitOfWork.Candidates
                .Where(x => x.UserId == command.CurrentUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!candidateId.HasValue)
            {
                return OperationResult.Failure("Candidato no encontrado.");
            }

            var existingCount = await _unitOfWork.Resumes.CountAsync(x => x.CandidateId == candidateId.Value, cancellationToken);
            if (existingCount >= MaxResumesPerCandidate)
            {
                return OperationResult.Failure("Ya alcanzaste el limite de 3 CVs.");
            }

            if (command.IsPreferred)
            {
                var currentResumes = await _unitOfWork.Resumes
                    .Where(x => x.CandidateId == candidateId.Value)
                    .ToListAsync(cancellationToken);
                foreach (var current in currentResumes)
                {
                    current.IsPreferred = false;
                }
            }

            _unitOfWork.Add(new Resume
            {
                CandidateId = candidateId.Value,
                FileName = command.FileName,
                FilePath = command.StoredPath,
                ContentType = command.ContentType,
                FileSizeBytes = command.FileSizeBytes,
                UploadedDate = DateOnly.FromDateTime(DateTime.UtcNow),
                IsPreferred = command.IsPreferred
            });

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult.Success();
        }
    }
}
