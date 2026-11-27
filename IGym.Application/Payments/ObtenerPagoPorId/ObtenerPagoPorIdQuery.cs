using IGym.Application.Common.Models;
using IGym.Application.Payments.DTOs;
using MediatR;

namespace IGym.Application.Payments.ObtenerPagoPorId;

public sealed record ObtenerPagoPorIdQuery(int Id) : IRequest<Resultado<PagoDto>>;
