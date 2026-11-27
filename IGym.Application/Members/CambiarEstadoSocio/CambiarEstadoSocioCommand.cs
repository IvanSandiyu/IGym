using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Members.CambiarEstadoSocio;

public sealed record CambiarEstadoSocioCommand(int Id, bool Activo) : IRequest<Resultado>;
