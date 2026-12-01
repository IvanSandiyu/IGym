using IGym.Application.Members.DTOs;
using IGym.Domain.Entities;

namespace IGym.Application.Common.Mapeos;

public static class SocioMapeos
{
    public static SocioDto MapearDto(this Socio socio, DateOnly hoy)
    {
        var membresia = socio.MembresiaActual(hoy)
            ?? socio.Membresias.OrderByDescending(m => m.Vigencia.Fin).FirstOrDefault();

        return new SocioDto(
            socio.Id,
            socio.Documento,
            socio.Nombre,
            socio.Apellido,
            socio.NombreCompleto,
            socio.Telefono,
            socio.Email?.Valor,
            socio.FechaAlta,
            socio.Activo,
            socio.EsProfesor,
            membresia?.MapearResumen(hoy));
    }
}
