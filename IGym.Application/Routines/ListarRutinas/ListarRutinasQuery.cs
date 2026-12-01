using IGym.Application.Common.Models;
using IGym.Application.Routines.DTOs;
using MediatR;

namespace IGym.Application.Routines.ListarRutinas;

public sealed record ListarRutinasQuery() : IRequest<Resultado<IReadOnlyList<RutinaDto>>>;
