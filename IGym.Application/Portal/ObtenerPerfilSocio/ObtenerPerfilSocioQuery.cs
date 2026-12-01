using IGym.Application.Common.Models;
using IGym.Application.Portal.DTOs;
using MediatR;

namespace IGym.Application.Portal.ObtenerPerfilSocio;

public sealed record ObtenerPerfilSocioQuery : IRequest<Resultado<SocioPortalDto>>;
