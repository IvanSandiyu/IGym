using IGym.Application.Members.DTOs;
using IGym.Application.Memberships.DTOs;
using IGym.Domain.Entities;
using IGym.Domain.Enums;

namespace IGym.Application.Common.Mapeos;

public static class MembresiaMapeos
{
    public static MembresiaResumenDto MapearResumen(this Membresia membresia, DateOnly hoy)
    {
        return new MembresiaResumenDto(
            membresia.Id,
            membresia.PlanId,
            membresia.Plan?.Nombre ?? string.Empty,
            membresia.Vigencia.Inicio,
            membresia.Vigencia.Fin,
            EstadoTexto(membresia, hoy),
            membresia.EstaVigente(hoy),
            membresia.PrecioPagado.Monto,
            membresia.PrecioPagado.Moneda);
    }

    public static MembresiaDto MapearDto(this Membresia membresia, DateOnly hoy)
    {
        return new MembresiaDto(
            membresia.Id,
            membresia.SocioId,
            membresia.Socio?.NombreCompleto ?? string.Empty,
            membresia.Socio?.Documento ?? string.Empty,
            membresia.PlanId,
            membresia.Plan?.Nombre ?? string.Empty,
            membresia.Vigencia.Inicio,
            membresia.Vigencia.Fin,
            EstadoTexto(membresia, hoy),
            membresia.EstaVigente(hoy),
            membresia.PrecioPagado.Monto,
            membresia.PrecioPagado.Moneda,
            membresia.FechaCreacion);
    }

    public static string EstadoTexto(Membresia membresia, DateOnly hoy)
    {
        return membresia.Estado switch
        {
            EstadoMembresia.Cancelada => nameof(EstadoMembresia.Cancelada),
            EstadoMembresia.Congelada => nameof(EstadoMembresia.Congelada),
            _ => membresia.Vigencia.Fin < hoy
                ? nameof(EstadoMembresia.Vencida)
                : membresia.Vigencia.Inicio > hoy
                    ? "Programada"
                    : nameof(EstadoMembresia.Activa)
        };
    }
}
