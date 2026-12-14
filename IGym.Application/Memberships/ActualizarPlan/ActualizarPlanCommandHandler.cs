using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using IGym.Application.Memberships.ListarPlanes;
using IGym.Domain.ObjectValue;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace IGym.Application.Memberships.ActualizarPlan;

public sealed class ActualizarPlanCommandHandler : IRequestHandler<ActualizarPlanCommand, Resultado<PlanDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IMemoryCache _cache;

    public ActualizarPlanCommandHandler(IApplicationDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<Resultado<PlanDto>> Handle(
        ActualizarPlanCommand request,
        CancellationToken cancellationToken)
    {
        var plan = await _db.Planes
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (plan is null)
        {
            return Resultado<PlanDto>.Falla("El plan no existe.", 404);
        }

        plan.Actualizar(request.Nombre, Dinero.Crear(request.Precio), request.DuracionDias);
        plan.CambiarEstado(request.Activo);

        await _db.SaveChangesAsync(cancellationToken);

        // El listado se cachea durante unos segundos: se invalida para que la UI
        // vea el precio nuevo sin esperar a que venza la entrada.
        ListarPlanesQueryHandler.InvalidarCache(_cache);

        return Resultado<PlanDto>.Ok(plan.MapearDto());
    }
}
