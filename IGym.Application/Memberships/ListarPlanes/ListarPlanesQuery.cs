using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using MediatR;

namespace IGym.Application.Memberships.ListarPlanes;

public sealed record ListarPlanesQuery(bool? SoloActivos = null) : IRequest<Resultado<IReadOnlyList<PlanDto>>>;
