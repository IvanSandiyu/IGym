using FluentValidation;

namespace IGym.Application.Checkins.RegistrarIngreso;

public sealed class RegistrarIngresoCommandValidator : AbstractValidator<RegistrarIngresoCommand>
{
    public RegistrarIngresoCommandValidator()
    {
        RuleFor(x => x.Documento)
            .NotEmpty().WithMessage("El DNI es obligatorio.")
            .Must(SerDocumentoValido).WithMessage("El DNI debe contener entre 7 y 8 dígitos, sin letras.");
    }

    private static bool SerDocumentoValido(string documento)
    {
        var limpio = (documento ?? string.Empty).Trim();
        return limpio.Length is 7 or 8 && limpio.All(char.IsDigit);
    }
}
