namespace IGym.Application.Common.Interfaces;

/// <summary>
/// Reloj de la aplicación, independiente de la zona horaria del servidor.
/// </summary>
public interface IProveedorFechaHora
{
    DateTime AhoraUtc { get; }

    DateTime AhoraLocal { get; }

    DateOnly Hoy { get; }

    DateTime ConvertirALocal(DateTime fechaUtc);

    /// <summary>
    /// Devuelve el rango UTC que corresponde a un día completo en la zona horaria del gimnasio.
    /// </summary>
    (DateTime InicioUtc, DateTime FinUtc) RangoUtcDelDia(DateOnly fecha);

    /// <summary>
    /// Devuelve el rango UTC que corresponde a un mes completo en la zona horaria del gimnasio.
    /// </summary>
    (DateTime InicioUtc, DateTime FinUtc) RangoUtcDelMes(DateOnly fecha);
}
