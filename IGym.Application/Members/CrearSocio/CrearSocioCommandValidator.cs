using FluentValidation;

namespace IGym.Application.Members.CrearSocio;

public sealed class CrearSocioCommandValidator : AbstractValidator<CrearSocioCommand>
{
    public CrearSocioCommandValidator()
    {
        RuleFor(x => x.Documento)
            .NotEmpty().WithMessage("El DNI es obligatorio.")
            .Must(SerDocumentoValido).WithMessage("El DNI debe contener entre 7 y 8 dígitos, sin letras.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MinimumLength(2).WithMessage("El nombre debe tener al menos 2 caracteres.")
            .MaximumLength(100).WithMessage("El nombre no puede superar los 100 caracteres.");

        RuleFor(x => x.Apellido)
            .NotEmpty().WithMessage("El apellido es obligatorio.")
            .MinimumLength(2).WithMessage("El apellido debe tener al menos 2 caracteres.")
            .MaximumLength(100).WithMessage("El apellido no puede superar los 100 caracteres.");

        RuleFor(x => x.Telefono)
            .NotEmpty().WithMessage("El teléfono es obligatorio.")
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.")
            .Must(SerTelefonoValido).WithMessage("El teléfono debe contener al menos 6 dígitos y solo puede incluir números, espacios, +, - y paréntesis.");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El email no es válido.")
            .MaximumLength(200).WithMessage("El email no puede superar los 200 caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }

    private static bool SerDocumentoValido(string documento)
    {
        var limpio = (documento ?? string.Empty).Trim();
        return limpio.Length is 7 or 8 && limpio.All(char.IsDigit);
    }

    private static bool SerTelefonoValido(string telefono)
    {
        var limpio = (telefono ?? string.Empty).Trim();
        return limpio.Count(char.IsDigit) >= 6
            && limpio.All(c => char.IsDigit(c) || c is '+' or '-' or ' ' or '(' or ')');
    }
}
