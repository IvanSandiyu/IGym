using IGym.Application.Common.Models;
using IGym.Application.Routines.DTOs;
using MediatR;

namespace IGym.Application.Routines.ActualizarEjercicio;

public sealed record ActualizarEjercicioCommand(
    int RutinaId,
    int RutinaEjercicioId,
    decimal Peso,
    int Repeticiones) : IRequest<Resultado<RutinaEjercicioDto>>;
