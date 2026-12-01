using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;

namespace IGym.Application.Members.ActualizarSocio;

public sealed record ActualizarSocioCommand(
    int Id,
    string Nombre,
    string Apellido,
    string Telefono,
    string? Email = null,
    bool? EsProfesor = null) : IRequest<Resultado<SocioDto>>;
