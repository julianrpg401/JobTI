using Application.Abstractions.Persistence;
using Application.Common;
using Application.CQRS;
using Core.Entities;
using MappShark;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Recruiter.Handlers
{
    public class CreateOfferCommandHandler : ICommandHandler<CreateOfferCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateOfferCommand> _validator;

        public CreateOfferCommandHandler(IUnitOfWork unitOfWork, IValidator<CreateOfferCommand> validator)
        {
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task<OperationResult> HandleAsync(CreateOfferCommand command, CancellationToken cancellationToken = default)
        {
            var validation = await _validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
            {
                return OperationResult.Failure(validation.Errors[0].ErrorMessage);
            }

            var recruiterId = await _unitOfWork.Recruiters
                .Where(x => x.UserId == command.RecruiterUserId)
                .Select(x => (int?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (!recruiterId.HasValue)
            {
                return OperationResult.Failure("Reclutador no encontrado.");
            }

            var parsedSkills = ParseSkillTags(command.SkillTags);
            if (parsedSkills.Count == 0)
            {
                return OperationResult.Failure("Debes ingresar al menos una skill.");
            }

            if (parsedSkills.Count > 10)
            {
                return OperationResult.Failure("Solo puedes agregar hasta 10 skills por oferta.");
            }

            // MappShark mapea los campos con nombre idéntico y aplica Trim() a JobTitle/Description
            var offer = Mapper.Map<CreateOfferCommand, JobOffer>(command);
            offer.RecruiterId = recruiterId.Value;

            _unitOfWork.Add(offer);

            var normalizedSkills = parsedSkills.Select(x => x.ToLowerInvariant()).ToList();
            var existingSkills = await _unitOfWork.Skills
                .Where(x => normalizedSkills.Contains(x.Name.ToLower()))
                .ToListAsync(cancellationToken);

            var allSkills = new List<Skill>(existingSkills);
            foreach (var skillName in parsedSkills)
            {
                var exists = existingSkills.Any(x => string.Equals(x.Name, skillName, StringComparison.OrdinalIgnoreCase));
                if (exists) continue;

                var newSkill = new Skill { Name = skillName };
                _unitOfWork.Add(newSkill);
                allSkills.Add(newSkill);
            }

            var links = allSkills
                .Select(skill => new JobOfferSkill { JobOffer = offer, Skill = skill })
                .ToList();

            _unitOfWork.AddRange(links);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return OperationResult.Success();
        }

        private static List<string> ParseSkillTags(string input) =>
            input.Split([',', ';', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
    }
}
