using IGym.Application.Auth.DTOs;
using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Auth.Me;

public sealed record ObtenerUsuarioActualQuery : IRequest<Resultado<UsuarioDto>>;
