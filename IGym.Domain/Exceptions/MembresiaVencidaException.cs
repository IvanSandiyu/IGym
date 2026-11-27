namespace IGym.Domain.Exceptions;

/// <summary>
/// Se lanza cuando un socio intenta ingresar sin una membresía vigente.
/// </summary>
public sealed class MembresiaVencidaException : DomainException
{
    public MembresiaVencidaException(int socioId, string mensaje) : base(mensaje)
    {
        SocioId = socioId;
    }

    public int SocioId { get; }
}
