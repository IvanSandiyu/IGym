namespace IGym.Domain.Exceptions;

/// <summary>
/// Excepción que representa una regla de negocio incumplida.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string mensaje) : base(mensaje)
    {
    }

    public DomainException(string mensaje, Exception innerException) : base(mensaje, innerException)
    {
    }
}
