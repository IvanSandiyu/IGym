using IGym.Application.Common.Models;
using IGym.Application.Routines.DTOs;
using MediatR;

namespace IGym.Application.Routines.HistorialCargas;

/// <summary>
/// Consulta el historial de peso y repeticiones del socio autenticado.
/// Las fechas <paramref name="Desde"/> y <paramref name="Hasta"/> son inclusivas
/// y se interpretan en la zona horaria del gimnasio.
/// </summary>
public sealed record HistorialCargasQuery(
    DateOnly? Desde,
    DateOnly? Hasta,
    string? EjercicioId) : IRequest<Resultado<HistorialCargasDto>>;
