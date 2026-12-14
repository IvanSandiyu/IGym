using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace IGym.Application.Memberships.ListarPlanes;

public sealed class ListarPlanesQueryHandler
    : IRequestHandler<ListarPlanesQuery, Resultado<IReadOnlyList<PlanDto>>>
{
    private const int SegundosDeCache = 60;

    private readonly IApplicationDbContext _db;
    private readonly IMemoryCache _cache;

    public ListarPlanesQueryHandler(IApplicationDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    /// <summary>
    /// Quita del caché todos los listados de planes después de una modificación.
    /// </summary>
    public static void InvalidarCache(IMemoryCache cache)
    {
        cache.Remove("planes:todos");
        cache.Remove("planes:True");
        cache.Remove("planes:False");
    }

    public async Task<Resultado<IReadOnlyList<PlanDto>>> Handle(
        ListarPlanesQuery request,
        CancellationToken cancellationToken)
    {
        var clave = $"planes:{request.SoloActivos?.ToString() ?? "todos"}";

        if (_cache.TryGetValue(clave, out IReadOnlyList<PlanDto>? cacheado) && cacheado is not null)
        {
            return Resultado<IReadOnlyList<PlanDto>>.Ok(cacheado);
        }

        var query = _db.Planes.AsNoTracking().AsQueryable();

        if (request.SoloActivos == true)
        {
            query = query.Where(p => p.Activo);
        }

        var planes = await query
            .OrderBy(p => p.DuracionDias)
            .ThenBy(p => p.Nombre)
            .ToListAsync(cancellationToken);

        var dtos = planes.Select(p => p.MapearDto()).ToList();

        _cache.Set(clave, (IReadOnlyList<PlanDto>)dtos, TimeSpan.FromSeconds(SegundosDeCache));

        return Resultado<IReadOnlyList<PlanDto>>.Ok(dtos);
    }
}
