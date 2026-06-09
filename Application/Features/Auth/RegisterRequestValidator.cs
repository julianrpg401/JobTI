using FluentValidation;

namespace Application.Features.Auth
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("La contrasena es obligatoria.")
                .MinimumLength(8).WithMessage("La contrasena debe tener al menos 8 caracteres.")
                .Matches("[A-Z]").WithMessage("La contrasena debe incluir al menos una letra mayuscula.")
                .Matches("[a-z]").WithMessage("La contrasena debe incluir al menos una letra minuscula.")
                .Matches("[0-9]").WithMessage("La contrasena debe incluir al menos un numero.")
                .Matches("[^a-zA-Z0-9]").WithMessage("La contrasena debe incluir al menos un caracter especial.");
            RuleFor(x => x.ConfirmPassword)
                .Equal(x => x.Password)
                .WithMessage("La confirmacion no coincide.");
            RuleFor(x => x.Role)
                .Must(role => role is "Candidate" or "Recruiter")
                .WithMessage("Rol invalido.");
            RuleFor(x => x.Phone).MaximumLength(20).When(x => !string.IsNullOrWhiteSpace(x.Phone));
            RuleFor(x => x.Address).MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.Address));
        }
    }
}