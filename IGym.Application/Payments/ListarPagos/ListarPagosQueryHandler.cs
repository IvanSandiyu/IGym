using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Payments.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Payments.ListarPagos;

public sealed class ListarPagosQueryHandler
    : IRequestHandler<ListarPagosQuery, Resultado<Paginado<PagoDto>>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ListarPagosQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<Paginado<PagoDto>>> Handle(
        ListarPagosQuery request,
        CancellationToken cancellationToken)
    {
        if (request.Desde is { } desde && request.Hasta is { } hasta && desde > hasta)
        {
            return Resultado<Paginado<PagoDto>>.Falla("La fecha desde no puede ser posterior a la fecha hasta.", 400);
        }

        var pagina = Math.Max(1, request.Pagina);
        var tamanoPagina = Math.Clamp(request.TamanoPagina, 1, 100);

        var query = _db.Pagos.AsNoTracking().AsQueryable();

        if (request.SocioId is { } socioId)
        {
            query = query.Where(p => p.SocioId == socioId);
        }

        if (request.MedioPago is { } medioPago)
        {
            query = query.Where(p => p.MedioPago == medioPago);
        }

        if (request.Desde is { } fechaDesde)
        {
            var (inicioUtc, _) = _fechaHora.RangoUtcDelDia(fechaDesde);
            query = query.Where(p => p.FechaPago >= inicioUtc);
        }

        if (request.Hasta is { } fechaHasta)
        {
            var (_, finUtc) = _fechaHora.RangoUtcDelDia(fechaHasta);
            query = query.Where(p => p.FechaPago < finUtc);
        }

        var total = await query.CountAsync(cancellationToken);

        var pagos = await query
            .Include(p => p.Socio)
            .Include(p => p.Membresia)
                .ThenInclude(m => m.Plan)
            .OrderByDescending(p => p.FechaPago)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        var hoy = _fechaHora.Hoy;
        var items = pagos.Select(p => p.MapearDto(hoy)).ToList();

        return Resultado<Paginado<PagoDto>>.Ok(
            new Paginado<PagoDto>(items, total, pagina, tamanoPagina));
    }
}
