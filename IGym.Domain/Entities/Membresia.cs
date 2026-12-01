using IGym.Domain.Common;
using IGym.Domain.Enums;
using IGym.Domain.Exceptions;
using IGym.Domain.ObjectValue;

namespace IGym.Domain.Entities;

/// <summary>
/// Período pagado durante el cual un socio puede ingresar al gimnasio.
/// </summary>
public class Membresia : EntidadBase
{
    private Membresia()
    {
    }

    public int SocioId { get; private set; }

    public Socio Socio { get; private set; } = null!;

    public int PlanId { get; private set; }

    public PlanMembresia Plan { get; private set; } = null!;

    public RangoFechas Vigencia { get; private set; } = null!;

    public EstadoMembresia Estado { get; private set; }

    public Dinero PrecioPagado { get; private set; } = null!;

    /// <summary>
    /// Token de concurrencia para evitar actualizaciones perdidas.
    /// </summary>
    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public static Membresia Crear(
        Socio socio,
        PlanMembresia plan,
        RangoFechas vigencia,
        Dinero precioPagado)
    {
        if (socio is null)
        {
            throw new DomainException("El socio es obligatorio.");
        }

        if (plan is null)
        {
            throw new DomainException("El plan es obligatorio.");
        }

        if (vigencia is null)
        {
            throw new DomainException("La vigencia es obligatoria.");
        }

        if (precioPagado is null || precioPagado.EsCero)
        {
            throw new DomainException("El precio pagado debe ser mayor a cero.");
        }

        return new Membresia
        {
            SocioId = socio.Id,
            Socio = socio,
            PlanId = plan.Id,
            Plan = plan,
            Vigencia = vigencia,
            PrecioPagado = precioPagado,
            Estado = EstadoMembresia.Activa
        };
    }

    /// <summary>
    /// Indica si la membresía está activa y la fecha indicada cae dentro de su vigencia.
    /// </summary>
    public bool EstaVigente(DateOnly hoy) => Estado == EstadoMembresia.Activa && Vigencia.Contiene(hoy);

    /// <summary>
    /// Sincroniza el estado almacenado con las fechas de vigencia.
    /// </summary>
    public void ActualizarEstado(DateOnly hoy)
    {
        if (Estado is EstadoMembresia.Cancelada or EstadoMembresia.Congelada)
        {
            return;
        }

        Estado = Vigencia.EstaVencido(hoy) ? EstadoMembresia.Vencida : EstadoMembresia.Activa;
    }

    public void Cancelar() => Estado = EstadoMembresia.Cancelada;

    public void Congelar() => Estado = EstadoMembresia.Congelada;
}
