using IGym.Application.Common.Models;
using IGym.Application.Routines.DTOs;
using MediatR;

namespace IGym.Application.Routines.CrearRutina;

public sealed record CrearRutinaCommand(string Nombre) : IRequest<Resultado<RutinaDto>>;
