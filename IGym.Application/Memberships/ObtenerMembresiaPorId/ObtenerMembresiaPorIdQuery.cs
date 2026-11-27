using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using MediatR;

namespace IGym.Application.Memberships.ObtenerMembresiaPorId;

public sealed record ObtenerMembresiaPorIdQuery(int Id) : IRequest<Resultado<MembresiaDto>>;
