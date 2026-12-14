using IGym.Application.Common.Models;
using IGym.Application.Payments.DTOs;
using MediatR;

namespace IGym.Application.Payments.AnularPago;

public sealed record AnularPagoCommand(int Id, string? Motivo = null)
    : IRequest<Resultado<PagoDto>>;
