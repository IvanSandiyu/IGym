using IGym.Domain.Exceptions;

namespace IGym.Domain.ObjectValue;

/// <summary>
/// Rango de fechas inclusivo (inicio y fin forman parte del rango).
/// </summary>
public sealed class RangoFechas : IEquatable<RangoFechas>
{
    private RangoFechas()
    {
    }

    private RangoFechas(DateOnly inicio, DateOnly fin)
    {
        Inicio = inicio;
        Fin = fin;
    }

    public DateOnly Inicio { get; private set; }

    public DateOnly Fin { get; private set; }

    public int DuracionDias => Fin.DayNumber - Inicio.DayNumber + 1;

    public static RangoFechas Crear(DateOnly inicio, DateOnly fin)
    {
        if (fin < inicio)
        {
            throw new DomainException("La fecha de fin no puede ser anterior a la fecha de inicio.");
        }

        return new RangoFechas(inicio, fin);
    }

    /// <summary>
    /// Crea un rango que comienza en <paramref name="inicio"/> y dura la cantidad de días indicada.
    /// </summary>
    public static RangoFechas DesdeDias(DateOnly inicio, int dias)
    {
        if (dias <= 0)
        {
            throw new DomainException("La duración debe ser mayor a cero días.");
        }

        return Crear(inicio, inicio.AddDays(dias - 1));
    }

    public bool Contiene(DateOnly fecha) => fecha >= Inicio && fecha <= Fin;

    public bool EstaVencido(DateOnly hoy) => Fin < hoy;

    public bool EstaVigente(DateOnly hoy) => Contiene(hoy);

    public bool Equals(RangoFechas? other)
    {
        return other is not null && Inicio == other.Inicio && Fin == other.Fin;
    }

    public override bool Equals(object? obj) => Equals(obj as RangoFechas);

    public override int GetHashCode() => HashCode.Combine(Inicio, Fin);

    public override string ToString() => $"{Inicio:yyyy-MM-dd} a {Fin:yyyy-MM-dd}";
}
