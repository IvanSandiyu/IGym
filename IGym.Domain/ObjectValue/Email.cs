using System.Net.Mail;
using IGym.Domain.Exceptions;

namespace IGym.Domain.ObjectValue;

/// <summary>
/// Dirección de correo electrónico validada y normalizada.
/// </summary>
public sealed class Email : IEquatable<Email>
{
    private Email()
    {
    }

    private Email(string valor)
    {
        Valor = valor;
    }

    public string Valor { get; private set; } = string.Empty;

    public static Email Crear(string valor)
    {
        var normalizado = (valor ?? string.Empty).Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(normalizado) || normalizado.Length > 200)
        {
            throw new DomainException("El email no es válido.");
        }

        try
        {
            var direccion = new MailAddress(normalizado);
            if (!string.Equals(direccion.Address, normalizado, StringComparison.OrdinalIgnoreCase))
            {
                throw new FormatException();
            }
        }
        catch (FormatException)
        {
            throw new DomainException("El email no es válido.");
        }

        return new Email(normalizado);
    }

    public bool Equals(Email? other) => other is not null && Valor == other.Valor;

    public override bool Equals(object? obj) => Equals(obj as Email);

    public override int GetHashCode() => Valor.GetHashCode(StringComparison.Ordinal);

    public override string ToString() => Valor;
}
