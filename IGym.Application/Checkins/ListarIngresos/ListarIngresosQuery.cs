using IGym.Application.Checkins.DTOs;
using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Checkins.ListarIngresos;

public sealed record ListarIngresosQuery(
    DateOnly? Fecha = null,
    int? SocioId = null,
    bool? SoloAutorizados = null,
    int Pagina = 1,
    int TamanoPagina = 20) : IRequest<Resultado<Paginado<IngresoDto>>>;
