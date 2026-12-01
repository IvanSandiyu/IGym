using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Routines.EliminarRutina;

public sealed record EliminarRutinaCommand(int RutinaId) : IRequest<Resultado>;
