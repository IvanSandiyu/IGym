using FluentValidation;

namespace IGym.Application.Routines.RenombrarRutina;

public sealed class RenombrarRutinaCommandValidator : AbstractValidator<RenombrarRutinaCommand>
{
    public RenombrarRutinaCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la rutina es obligatorio.")
            .MaximumLength(60).WithMessage("El nombre no puede superar los 60 caracteres.");
    }
}
