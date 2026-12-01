using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Routines.EliminarEjercicio;

public sealed record EliminarEjercicioCommand(int RutinaId, int RutinaEjercicioId)
    : IRequest<Resultado>;
