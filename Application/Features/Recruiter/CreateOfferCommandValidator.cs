using FluentValidation;

namespace Application.Features.Recruiter
{
    public class CreateOfferCommandValidator : AbstractValidator<CreateOfferCommand>
    {
        public CreateOfferCommandValidator()
        {
            RuleFor(x => x.JobTitle).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
            RuleFor(x => x.Salary).NotNull().GreaterThan(0);
            RuleFor(x => x.StartDate)
                .LessThanOrEqualTo(x => x.EndDate)
                .WithMessage("La fecha de inicio no puede ser mayor a la fecha de cierre.");
            RuleFor(x => x.SkillTags).NotEmpty();
        }
    }
}
