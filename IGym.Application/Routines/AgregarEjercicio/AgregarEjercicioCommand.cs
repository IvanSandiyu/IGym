using IGym.Application.Common.Models;
using IGym.Application.Routines.DTOs;
using MediatR;

namespace IGym.Application.Routines.AgregarEjercicio;

public sealed record AgregarEjercicioCommand(
    int RutinaId,
    string EjercicioId,
    string Nombre,
    string Grupo,
    string Musculo,
    string Equipo,
    string GifUrl,
    decimal Peso = 0,
    int Repeticiones = 0) : IRequest<Resultado<RutinaDto>>;
