using FluentValidation;

namespace IGym.Application.Portal.CambiarPasswordSocio;

public sealed class CambiarPasswordSocioCommandValidator : AbstractValidator<CambiarPasswordSocioCommand>
{
    public CambiarPasswordSocioCommandValidator()
    {
        RuleFor(x => x.PasswordActual)
            .NotEmpty().WithMessage("La contraseña actual es obligatoria.")
            .MaximumLength(100).WithMessage("La contraseña actual no es válida.");

        RuleFor(x => x.PasswordNueva)
            .NotEmpty().WithMessage("La nueva contraseña es obligatoria.")
            .MinimumLength(8).WithMessage("La nueva contraseña debe tener al menos 8 caracteres.")
            .MaximumLength(100).WithMessage("La nueva contraseña no puede superar los 100 caracteres.");
    }
}
