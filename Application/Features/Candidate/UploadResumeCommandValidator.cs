using FluentValidation;

namespace Application.Features.Candidate
{
    public class UploadResumeCommandValidator : AbstractValidator<UploadResumeCommand>
    {
        private const long MaxPdfSizeBytes = 2_621_440L; // 2.5 MB

        public UploadResumeCommandValidator()
        {
            RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
            RuleFor(x => x.StoredPath).NotEmpty().MaximumLength(500);
            RuleFor(x => x.FileSizeBytes)
                .GreaterThan(0)
                .LessThanOrEqualTo(MaxPdfSizeBytes)
                .WithMessage("El archivo PDF no puede superar 2.5 MB.");
            RuleFor(x => x.ContentType)
                .Equal("application/pdf")
                .WithMessage("Solo se permiten archivos PDF.");
        }
    }
}
