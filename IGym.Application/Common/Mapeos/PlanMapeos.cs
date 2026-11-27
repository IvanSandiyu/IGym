using IGym.Application.Memberships.DTOs;
using IGym.Domain.Entities;

namespace IGym.Application.Common.Mapeos;

public static class PlanMapeos
{
    public static PlanDto MapearDto(this PlanMembresia plan)
    {
        return new PlanDto(
            plan.Id,
            plan.Nombre,
            plan.Precio.Monto,
            plan.Precio.Moneda,
            plan.DuracionDias,
            plan.Activo);
    }
}
