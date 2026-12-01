using FluentValidation;

namespace IGym.Application.Routines.ActualizarEjercicio;

public sealed class ActualizarEjercicioCommandValidator : AbstractValidator<ActualizarEjercicioCommand>
{
    public ActualizarEjercicioCommandValidator()
    {
        RuleFor(x => x.Peso)
            .GreaterThanOrEqualTo(0).WithMessage("El peso no puede ser negativo.")
            .LessThanOrEqualTo(10000).WithMessage("El peso no puede superar los 10.000 kg.");

        RuleFor(x => x.Repeticiones)
            .GreaterThanOrEqualTo(0).WithMessage("Las repeticiones no pueden ser negativas.")
            .LessThanOrEqualTo(10000).WithMessage("Las repeticiones no pueden superar 10.000.");
    }
}
