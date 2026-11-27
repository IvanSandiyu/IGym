using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;

namespace IGym.Application.Members.ObtenerSocioPorId;

public sealed record ObtenerSocioPorIdQuery(int Id) : IRequest<Resultado<SocioDto>>;
