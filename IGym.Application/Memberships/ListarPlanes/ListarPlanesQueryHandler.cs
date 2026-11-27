using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Memberships.ListarPlanes;

public sealed class ListarPlanesQueryHandler
    : IRequestHandler<ListarPlanesQuery, Resultado<IReadOnlyList<PlanDto>>>
{
    private readonly IApplicationDbContext _db;

    public ListarPlanesQueryHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Resultado<IReadOnlyList<PlanDto>>> Handle(
        ListarPlanesQuery request,
        CancellationToken cancellationToken)
    {
        var query = _db.Planes.AsNoTracking().AsQueryable();

        if (request.SoloActivos == true)
        {
            query = query.Where(p => p.Activo);
        }

        var planes = await query
            .OrderBy(p => p.DuracionDias)
            .ThenBy(p => p.Nombre)
            .ToListAsync(cancellationToken);

        return Resultado<IReadOnlyList<PlanDto>>.Ok(planes.Select(p => p.MapearDto()).ToList());
    }
}
