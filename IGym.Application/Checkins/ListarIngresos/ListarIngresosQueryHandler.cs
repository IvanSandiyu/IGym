using IGym.Application.Checkins.DTOs;
using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Checkins.ListarIngresos;

public sealed class ListarIngresosQueryHandler
    : IRequestHandler<ListarIngresosQuery, Resultado<Paginado<IngresoDto>>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ListarIngresosQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<Paginado<IngresoDto>>> Handle(
        ListarIngresosQuery request,
        CancellationToken cancellationToken)
    {
        var pagina = Math.Max(1, request.Pagina);
        var tamanoPagina = Math.Clamp(request.TamanoPagina, 1, 100);

        var query = _db.Ingresos.AsNoTracking().AsQueryable();

        if (request.Fecha is { } fecha)
        {
            var (inicioUtc, finUtc) = _fechaHora.RangoUtcDelDia(fecha);
            query = query.Where(i => i.FechaHora >= inicioUtc && i.FechaHora < finUtc);
        }

        if (request.SocioId is { } socioId)
        {
            query = query.Where(i => i.SocioId == socioId);
        }

        if (request.SoloAutorizados is { } soloAutorizados)
        {
            query = query.Where(i => i.Autorizado == soloAutorizados);
        }

        var total = await query.CountAsync(cancellationToken);

        var ingresos = await query
            .Include(i => i.Socio)
            .OrderByDescending(i => i.FechaHora)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        var items = ingresos.Select(i => i.MapearDto()).ToList();

        return Resultado<Paginado<IngresoDto>>.Ok(
            new Paginado<IngresoDto>(items, total, pagina, tamanoPagina));
    }
}
