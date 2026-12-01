using FluentValidation;

namespace IGym.Application.Portal.LoginSocio;

public sealed class LoginSocioCommandValidator : AbstractValidator<LoginSocioCommand>
{
    public LoginSocioCommandValidator()
    {
        RuleFor(x => x.Documento)
            .NotEmpty().WithMessage("El DNI es obligatorio.")
            .MaximumLength(20).WithMessage("El DNI no es válido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("La contraseña es obligatoria.")
            .MaximumLength(100).WithMessage("La contraseña no puede superar los 100 caracteres.");
    }
}
