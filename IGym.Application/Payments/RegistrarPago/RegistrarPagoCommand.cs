using IGym.Application.Common.Models;
using IGym.Application.Payments.DTOs;
using IGym.Domain.Enums;
using MediatR;

namespace IGym.Application.Payments.RegistrarPago;

public sealed record RegistrarPagoCommand(
    int SocioId,
    MedioPago MedioPago,
    int? PlanId = null,
    string? Observaciones = null) : IRequest<Resultado<PagoDto>>;
