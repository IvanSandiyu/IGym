using FluentValidation;

namespace IGym.Application.Memberships.ActualizarPlan;

public sealed class ActualizarPlanCommandValidator : AbstractValidator<ActualizarPlanCommand>
{
    public ActualizarPlanCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El plan es obligatorio.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre del plan es obligatorio.")
            .MinimumLength(3).WithMessage("El nombre del plan debe tener al menos 3 caracteres.")
            .MaximumLength(100).WithMessage("El nombre del plan no puede superar los 100 caracteres.");

        RuleFor(x => x.Precio)
            .GreaterThan(0).WithMessage("El precio del plan debe ser mayor a cero.");

        RuleFor(x => x.DuracionDias)
            .InclusiveBetween(1, 366).WithMessage("La duración del plan debe estar entre 1 y 366 días.");
    }
}
