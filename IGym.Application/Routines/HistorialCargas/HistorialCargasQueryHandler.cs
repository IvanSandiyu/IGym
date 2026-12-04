using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Application.Routines.Common;
using IGym.Application.Routines.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Routines.HistorialCargas;

public sealed class HistorialCargasQueryHandler
    : IRequestHandler<HistorialCargasQuery, Resultado<HistorialCargasDto>>
{
    private const int MaximoRegistros = 2000;

    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;
    private readonly IProveedorFechaHora _fechaHora;

    public HistorialCargasQueryHandler(
        IApplicationDbContext db,
        ICurrentUserService usuarioActual,
        IProveedorFechaHora fechaHora)
    {
        _db = db;
        _usuarioActual = usuarioActual;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<HistorialCargasDto>> Handle(
        HistorialCargasQuery request,
        CancellationToken cancellationToken)
    {
        var socioId = await _db.ObtenerSocioIdAsync(_usuarioActual, cancellationToken);
        if (socioId is null)
        {
            return Resultado<HistorialCargasDto>.Falla("No hay un socio autenticado.", 401);
        }

        var consulta = _db.RegistrosCarga
            .AsNoTracking()
            .Where(r => r.SocioId == socioId.Value);

        if (request.Desde is { } desde)
        {
            var (inicioUtc, _) = _fechaHora.RangoUtcDelDia(desde);
            consulta = consulta.Where(r => r.FechaCreacion >= inicioUtc);
        }

        if (request.Hasta is { } hasta)
        {
            var (_, finUtc) = _fechaHora.RangoUtcDelDia(hasta);
            consulta = consulta.Where(r => r.FechaCreacion < finUtc);
        }

        if (!string.IsNullOrWhiteSpace(request.EjercicioId))
        {
            var ejercicioId = request.EjercicioId.Trim();
            consulta = consulta.Where(r => r.EjercicioId == ejercicioId);
        }

        var registros = await consulta
            .OrderByDescending(r => r.FechaCreacion)
            .ThenByDescending(r => r.Id)
            .Take(MaximoRegistros)
            .ToListAsync(cancellationToken);

        var items = registros
            .Select(r => new RegistroCargaDto(
                r.Id,
                r.EjercicioId,
                r.Nombre,
                r.Grupo,
                r.Musculo,
                r.Equipo,
                r.RutinaNombre,
                r.Peso,
                r.Repeticiones,
                r.Volumen,
                r.FechaCreacion,
                _fechaHora.ConvertirALocal(r.FechaCreacion)))
            .ToList();

        var resumen = new ResumenHistorialDto(
            items.Count,
            items.Count == 0 ? 0 : items.Max(r => r.Peso),
            items.Sum(r => r.Volumen),
            items.Sum(r => r.Repeticiones),
            items.Select(r => DateOnly.FromDateTime(r.FechaLocal)).Distinct().Count(),
            items
                .GroupBy(r => r.Nombre, StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(g => g.Count())
                .ThenBy(g => g.Key, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.Key)
                .FirstOrDefault());

        var ejercicios = await _db.RegistrosCarga
            .AsNoTracking()
            .Where(r => r.SocioId == socioId.Value)
            .Select(r => new { r.EjercicioId, r.Nombre })
            .Distinct()
            .OrderBy(r => r.Nombre)
            .ToListAsync(cancellationToken);

        return Resultado<HistorialCargasDto>.Ok(new HistorialCargasDto(
            items,
            resumen,
            ejercicios
                .Select(e => new EjercicioHistorialDto(e.EjercicioId, e.Nombre))
                .ToList()));
    }
}
