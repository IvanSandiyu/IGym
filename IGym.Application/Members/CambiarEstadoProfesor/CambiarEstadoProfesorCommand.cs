using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;

namespace IGym.Application.Members.CambiarEstadoProfesor;

public sealed record CambiarEstadoProfesorCommand(int SocioId, bool EsProfesor)
    : IRequest<Resultado<SocioDto>>;
