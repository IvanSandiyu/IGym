using IGym.Application.Common.Models;
using IGym.Application.Routines.DTOs;
using MediatR;

namespace IGym.Application.Routines.RenombrarRutina;

public sealed record RenombrarRutinaCommand(int RutinaId, string Nombre)
    : IRequest<Resultado<RutinaDto>>;
