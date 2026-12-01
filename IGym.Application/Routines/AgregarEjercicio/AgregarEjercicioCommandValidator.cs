using FluentValidation;

namespace IGym.Application.Routines.AgregarEjercicio;

public sealed class AgregarEjercicioCommandValidator : AbstractValidator<AgregarEjercicioCommand>
{
    public AgregarEjercicioCommandValidator()
    {
        RuleFor(x => x.EjercicioId)
            .NotEmpty().WithMessage("El identificador del ejercicio es obligatorio.")
            .MaximumLength(100).WithMessage("El identificador no es válido.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del ejercicio es obligatorio.")
            .MaximumLength(150).WithMessage("El nombre no puede superar los 150 caracteres.");

        RuleFor(x => x.Peso)
            .GreaterThanOrEqualTo(0).WithMessage("El peso no puede ser negativo.")
            .LessThanOrEqualTo(10000).WithMessage("El peso no puede superar los 10.000 kg.");

        RuleFor(x => x.Repeticiones)
            .GreaterThanOrEqualTo(0).WithMessage("Las repeticiones no pueden ser negativas.")
            .LessThanOrEqualTo(10000).WithMessage("Las repeticiones no pueden superar 10.000.");
    }
}
