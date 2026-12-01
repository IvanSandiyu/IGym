using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using IGym.Application.Memberships.DTOs;
using IGym.Domain.Enums;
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
        var hoy = _fechaHora.Hoy;

        var query = _db.Socios.AsNoTracking().AsQueryable();

        if (request.SoloActivos is { } soloActivos)
        {
            query = query.Where(s => s.Activo == soloActivos);
        }

        if (!string.IsNullOrWhiteSpace(request.Buscar))
        {
            var busqueda = $"%{EscaparLike(request.Buscar.Trim())}%";

            query = query.Where(s =>
                EF.Functions.Like(s.Documento, busqueda, "\\") ||
                EF.Functions.Like(s.Nombre, busqueda, "\\") ||
                EF.Functions.Like(s.Apellido, busqueda, "\\") ||
                EF.Functions.Like(s.Nombre + " " + s.Apellido, busqueda, "\\"));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(s => s.Apellido)
            .ThenBy(s => s.Nombre)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .Select(s => new SocioDto(
                s.Id,
                s.Documento,
                s.Nombre,
                s.Apellido,
                s.Nombre + " " + s.Apellido,
                s.Telefono,
                s.Email != null ? s.Email.Valor : null,
                s.FechaAlta,
                s.Activo,
                s.EsProfesor,
                s.Membresias
                    .Where(m => m.Estado != EstadoMembresia.Cancelada &&
                                m.Vigencia.Inicio <= hoy &&
                                m.Vigencia.Fin >= hoy)
                    .OrderByDescending(m => m.Vigencia.Fin)
                    .Select(m => new MembresiaResumenDto(
                        m.Id,
                        m.PlanId,
                        m.Plan != null ? m.Plan.Nombre : string.Empty,
                        m.Vigencia.Inicio,
                        m.Vigencia.Fin,
                        "Activa",
                        true,
                        m.PrecioPagado.Monto,
                        m.PrecioPagado.Moneda))
                    .FirstOrDefault()))
            .ToListAsync(cancellationToken);

        return Resultado<Paginado<SocioDto>>.Ok(
            new Paginado<SocioDto>(items, total, pagina, tamanoPagina));
    }

    private static string EscaparLike(string valor)
    {
        return valor
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_")
            .Replace("[", "\\[");
    }
}
