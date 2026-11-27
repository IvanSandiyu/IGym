using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Members.ListarSocios;

public sealed class ListarSociosQueryHandler
    : IRequestHandler<ListarSociosQuery, Resultado<Paginado<SocioDto>>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ListarSociosQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<Paginado<SocioDto>>> Handle(
        ListarSociosQuery request,
        CancellationToken cancellationToken)
    {
        var pagina = Math.Max(1, request.Pagina);
        var tamanoPagina = Math.Clamp(request.TamanoPagina, 1, 100);

        var query = _db.Socios.AsNoTracking().AsQueryable();

        if (request.SoloActivos is { } soloActivos)
        {
            query = query.Where(s => s.Activo == soloActivos);
        }

        if (!string.IsNullOrWhiteSpace(request.Buscar))
        {
            var busqueda = $"%{request.Buscar.Trim()}%";
            query = query.Where(s =>
                EF.Functions.Like(s.Documento, busqueda) ||
                EF.Functions.Like(s.Nombre, busqueda) ||
                EF.Functions.Like(s.Apellido, busqueda) ||
                EF.Functions.Like(s.Nombre + " " + s.Apellido, busqueda));
        }

        var total = await query.CountAsync(cancellationToken);

        var socios = await query
            .Include(s => s.Membresias)
                .ThenInclude(m => m.Plan)
            .OrderBy(s => s.Apellido)
            .ThenBy(s => s.Nombre)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        var hoy = _fechaHora.Hoy;
        var items = socios.Select(s => s.MapearDto(hoy)).ToList();

        return Resultado<Paginado<SocioDto>>.Ok(
            new Paginado<SocioDto>(items, total, pagina, tamanoPagina));
    }
}
