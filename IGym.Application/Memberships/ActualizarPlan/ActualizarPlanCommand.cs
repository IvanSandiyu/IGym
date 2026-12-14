using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using MediatR;

namespace IGym.Application.Memberships.ActualizarPlan;

public sealed record ActualizarPlanCommand(
    int Id,
    string Nombre,
    decimal Precio,
    int DuracionDias,
    bool Activo) : IRequest<Resultado<PlanDto>>;
