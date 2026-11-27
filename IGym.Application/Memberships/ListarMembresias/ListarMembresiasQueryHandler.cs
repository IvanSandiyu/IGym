using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Memberships.ListarMembresias;

public sealed class ListarMembresiasQueryHandler
    : IRequestHandler<ListarMembresiasQuery, Resultado<Paginado<MembresiaDto>>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ListarMembresiasQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<Paginado<MembresiaDto>>> Handle(
        ListarMembresiasQuery request,
        CancellationToken cancellationToken)
    {
        var pagina = Math.Max(1, request.Pagina);
        var tamanoPagina = Math.Clamp(request.TamanoPagina, 1, 100);
        var hoy = _fechaHora.Hoy;

        var query = _db.Membresias.AsNoTracking().AsQueryable();

        if (request.SocioId is { } socioId)
        {
            query = query.Where(m => m.SocioId == socioId);
        }

        if (request.Estado is { } estado)
        {
            // "Activa" y "Vencida" se calculan con las fechas, porque el estado almacenado
            // se sincroniza recién cuando el socio ingresa al gimnasio.
            query = estado switch
            {
                EstadoMembresia.Activa => query.Where(m =>
                    m.Estado == EstadoMembresia.Activa &&
                    m.Vigencia.Inicio <= hoy &&
                    m.Vigencia.Fin >= hoy),
                EstadoMembresia.Vencida => query.Where(m =>
                    m.Estado != EstadoMembresia.Cancelada &&
                    m.Vigencia.Fin < hoy),
                _ => query.Where(m => m.Estado == estado)
            };
        }

        if (request.Vigentes == true)
        {
            query = query.Where(m =>
                m.Estado != EstadoMembresia.Cancelada &&
                m.Vigencia.Inicio <= hoy &&
                m.Vigencia.Fin >= hoy);
        }

        if (request.Vigentes == false)
        {
            query = query.Where(m => m.Vigencia.Fin < hoy);
        }

        var total = await query.CountAsync(cancellationToken);

        var membresias = await query
            .Include(m => m.Socio)
            .Include(m => m.Plan)
            .OrderByDescending(m => m.Vigencia.Fin)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        var items = membresias.Select(m => m.MapearDto(hoy)).ToList();

        return Resultado<Paginado<MembresiaDto>>.Ok(
            new Paginado<MembresiaDto>(items, total, pagina, tamanoPagina));
    }
}
