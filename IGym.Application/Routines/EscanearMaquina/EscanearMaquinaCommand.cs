using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Routines.EscanearMaquina;

public sealed record EscanearMaquinaCommand(string ImagenBase64)
    : IRequest<Resultado<EscanearMaquinaDto>>;
