using IGym.Application.Checkins.DTOs;
using IGym.Domain.Entities;

namespace IGym.Application.Common.Mapeos;

public static class IngresoMapeos
{
    public static IngresoDto MapearDto(this Ingreso ingreso)
    {
        return new IngresoDto(
            ingreso.Id,
            ingreso.FechaHora,
            ingreso.Autorizado,
            ingreso.MotivoRechazo?.ToString(),
            ingreso.DocumentoIngresado,
            ingreso.SocioId,
            ingreso.Socio?.NombreCompleto,
            ingreso.MembresiaId);
    }
}
