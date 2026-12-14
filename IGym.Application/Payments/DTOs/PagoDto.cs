using IGym.Application.Memberships.DTOs;

namespace IGym.Application.Payments.DTOs;

public sealed record PagoDto(
    int Id,
    string NumeroRecibo,
    int SocioId,
    string Socio,
    string Documento,
    decimal Monto,
    string Moneda,
    string MedioPago,
    DateTime FechaPago,
    string? Observaciones,
    MembresiaResumenDto? Membresia,
    bool Anulado = false,
    DateTime? FechaAnulacionUtc = null,
    string? MotivoAnulacion = null);
