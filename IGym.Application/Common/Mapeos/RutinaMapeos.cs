using IGym.Application.Routines.DTOs;
using IGym.Domain.Entities;

namespace IGym.Application.Common.Mapeos;

public static class RutinaMapeos
{
    public static RutinaDto MapearDto(this Rutina rutina)
    {
        return new RutinaDto(
            rutina.Id,
            rutina.Nombre,
            rutina.Ejercicios.Count,
            rutina.Ejercicios
                .OrderBy(e => e.FechaCreacion)
                .ThenBy(e => e.Id)
                .Select(e => e.MapearDto())
                .ToList());
    }

    public static RutinaEjercicioDto MapearDto(this RutinaEjercicio ejercicio)
    {
        return new RutinaEjercicioDto(
            ejercicio.Id,
            ejercicio.EjercicioId,
            ejercicio.Nombre,
            ejercicio.Grupo,
            ejercicio.Musculo,
            ejercicio.Equipo,
            ejercicio.GifUrl,
            ejercicio.Peso,
            ejercicio.Repeticiones);
    }
}
