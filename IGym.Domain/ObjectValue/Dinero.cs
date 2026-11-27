using IGym.Domain.Exceptions;

namespace IGym.Domain.ObjectValue;

/// <summary>
/// Valor monetario con su moneda. Inmutable.
/// </summary>
public sealed class Dinero : IEquatable<Dinero>
{
    public const string MonedaPorDefecto = "ARS";

    private Dinero()
    {
    }

    private Dinero(decimal monto, string moneda)
    {
        Monto = monto;
        Moneda = moneda;
    }

    public decimal Monto { get; private set; }

    public string Moneda { get; private set; } = MonedaPorDefecto;

    public static Dinero Cero => Crear(0);

    public static Dinero Crear(decimal monto, string moneda = MonedaPorDefecto)
    {
        if (monto < 0)
        {
            throw new DomainException("El monto no puede ser negativo.");
        }

        if (string.IsNullOrWhiteSpace(moneda) || moneda.Trim().Length != 3)
        {
            throw new DomainException("La moneda debe tener tres letras (por ejemplo, ARS).");
        }

        return new Dinero(decimal.Round(monto, 2, MidpointRounding.AwayFromZero), moneda.Trim().ToUpperInvariant());
    }

    public bool EsCero => Monto == 0;

    public bool Equals(Dinero? other)
    {
        return other is not null && Monto == other.Monto && Moneda == other.Moneda;
    }

    public override bool Equals(object? obj) => Equals(obj as Dinero);

    public override int GetHashCode() => HashCode.Combine(Monto, Moneda);

    public override string ToString() => $"{Moneda} {Monto:N2}";
}
