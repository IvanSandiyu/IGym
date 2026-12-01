using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Portal.CambiarPasswordSocio;

public sealed record CambiarPasswordSocioCommand(
    string PasswordActual,
    string PasswordNueva) : IRequest<Resultado>;
