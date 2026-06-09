using FluentValidation;

namespace Application.Features.Auth;

public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("La contrasena es obligatoria.")
            .MinimumLength(8).WithMessage("La contrasena debe tener al menos 8 caracteres.")
            .Matches("[A-Z]").WithMessage("La contrasena debe incluir al menos una letra mayuscula.")
            .Matches("[a-z]").WithMessage("La contrasena debe incluir al menos una letra minuscula.")
            .Matches("[0-9]").WithMessage("La contrasena debe incluir al menos un numero.")
            .Matches("[^a-zA-Z0-9]").WithMessage("La contrasena debe incluir al menos un caracter especial.");
        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword)
            .WithMessage("La confirmacion no coincide.");
    }
}
