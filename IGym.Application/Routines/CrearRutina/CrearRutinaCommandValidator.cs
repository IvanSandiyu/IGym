using FluentValidation;

namespace IGym.Application.Routines.CrearRutina;

public sealed class CrearRutinaCommandValidator : AbstractValidator<CrearRutinaCommand>
{
    public CrearRutinaCommandValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la rutina es obligatorio.")
            .MinimumLength(1).WithMessage("El nombre de la rutina es obligatorio.")
            .MaximumLength(60).WithMessage("El nombre no puede superar los 60 caracteres.");
    }
}
