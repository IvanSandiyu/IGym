using FluentValidation;

namespace IGym.Application.Payments.RegistrarPago;

public sealed class RegistrarPagoCommandValidator : AbstractValidator<RegistrarPagoCommand>
{
    public RegistrarPagoCommandValidator()
    {
        RuleFor(x => x.SocioId)
            .GreaterThan(0).WithMessage("El socio es obligatorio.");

        RuleFor(x => x.MedioPago)
            .IsInEnum().WithMessage("El medio de pago no es válido.");

        RuleFor(x => x.PlanId)
            .GreaterThan(0).WithMessage("El plan no es válido.")
            .When(x => x.PlanId.HasValue);

        RuleFor(x => x.Observaciones)
            .MaximumLength(500).WithMessage("Las observaciones no pueden superar los 500 caracteres.");
    }
}
