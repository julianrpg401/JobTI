using FluentValidation;

namespace Application.Features.Auth;

public class VerifyEmailCodeCommandValidator : AbstractValidator<VerifyEmailCodeCommand>
{
    public VerifyEmailCodeCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Code)
            .NotEmpty()
            .Matches("^[0-9]+$")
            .WithMessage("El codigo debe contener solo numeros.")
            .Length(4, 10)
            .WithMessage("El codigo no tiene un formato valido.");
    }
}
