using IGym.Application.Common.Models;
using IGym.Application.Reports.DTOs;
using MediatR;

namespace IGym.Application.Reports.Recaudacion;

public sealed record ObtenerRecaudacionQuery(
    DateOnly Desde,
    DateOnly Hasta) : IRequest<Resultado<RecaudacionDto>>;
