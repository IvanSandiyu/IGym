using IGym.Application.Common.Models;
using IGym.Application.Payments.DTOs;
using IGym.Domain.Enums;
using MediatR;

namespace IGym.Application.Payments.ListarPagos;

public sealed record ListarPagosQuery(
    int? SocioId = null,
    DateOnly? Desde = null,
    DateOnly? Hasta = null,
    MedioPago? MedioPago = null,
    int Pagina = 1,
    int TamanoPagina = 20) : IRequest<Resultado<Paginado<PagoDto>>>;
