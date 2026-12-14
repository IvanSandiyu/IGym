using IGym.Application.Payments.DTOs;
using IGym.Domain.Entities;

namespace IGym.Application.Common.Mapeos;

public static class PagoMapeos
{
    public static PagoDto MapearDto(this Pago pago, DateOnly hoy)
    {
        return new PagoDto(
            pago.Id,
            pago.NumeroRecibo,
            pago.SocioId,
            pago.Socio?.NombreCompleto ?? string.Empty,
            pago.Socio?.Documento ?? string.Empty,
            pago.Monto.Monto,
            pago.Monto.Moneda,
            pago.MedioPago.ToString(),
            pago.FechaPago,
            pago.Observaciones,
            pago.Membresia?.MapearResumen(hoy),
            pago.Anulado,
            pago.FechaAnulacionUtc,
            pago.MotivoAnulacion);
    }
}
