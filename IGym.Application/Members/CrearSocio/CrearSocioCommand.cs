using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;

namespace IGym.Application.Members.CrearSocio;

public sealed record CrearSocioCommand(
    string Documento,
    string Nombre,
    string Apellido,
    string Telefono,
    string? Email = null,
    bool EsProfesor = false) : IRequest<Resultado<SocioDto>>;
