using FluentValidation;

namespace IGym.Application.Payments.AnularPago;

public sealed class AnularPagoCommandValidator : AbstractValidator<AnularPagoCommand>
{
    public AnularPagoCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("El pago es obligatorio.");

        RuleFor(x => x.Motivo)
            .MaximumLength(500).WithMessage("El motivo no puede superar los 500 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.Motivo));
    }
}
