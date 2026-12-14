using IGym.Domain.Common;
using IGym.Domain.Enums;
using IGym.Domain.Exceptions;
using IGym.Domain.ObjectValue;

namespace IGym.Domain.Entities;

/// <summary>
/// Registro de un pago realizado por un socio. Cada pago genera una membresía.
/// </summary>
public class Pago : EntidadBase
{
    private Pago()
    {
    }

    public int SocioId { get; private set; }

    public Socio Socio { get; private set; } = null!;

    public int MembresiaId { get; private set; }

    public Membresia Membresia { get; private set; } = null!;

    public Dinero Monto { get; private set; } = null!;

    public MedioPago MedioPago { get; private set; }

    public DateTime FechaPago { get; private set; }

    public string? Observaciones { get; private set; }

    public int? RegistradoPorUsuarioId { get; private set; }

    /// <summary>
    /// Indica que el pago fue registrado por error y no debe computarse como ingreso.
    /// </summary>
    public bool Anulado { get; private set; }

    public DateTime? FechaAnulacionUtc { get; private set; }

    public string? MotivoAnulacion { get; private set; }

    /// <summary>
    /// Token de concurrencia para evitar actualizaciones perdidas.
    /// </summary>
    [System.ComponentModel.DataAnnotations.Timestamp]
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    /// <summary>
    /// Número de recibo legible, derivado del identificador interno.
    /// </summary>
    public string NumeroRecibo => $"REC-{Id:D6}";

    public static Pago Crear(
        Socio socio,
        Membresia membresia,
        Dinero monto,
        MedioPago medioPago,
        DateTime fechaPagoUtc,
        string? observaciones = null,
        int? registradoPorUsuarioId = null)
    {
        if (socio is null)
        {
            throw new DomainException("El socio es obligatorio.");
        }

        if (membresia is null)
        {
            throw new DomainException("La membresía es obligatoria.");
        }

        if (monto is null || monto.EsCero)
        {
            throw new DomainException("El monto del pago debe ser mayor a cero.");
        }

        return new Pago
        {
            SocioId = socio.Id,
            Socio = socio,
            Membresia = membresia,
            Monto = monto,
            MedioPago = medioPago,
            FechaPago = fechaPagoUtc,
            Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim(),
            RegistradoPorUsuarioId = registradoPorUsuarioId,
            Anulado = false
        };
    }

    /// <summary>
    /// Marca el pago como anulado. No se puede anular dos veces.
    /// </summary>
    public void Anular(DateTime fechaAnulacionUtc, string? motivo = null)
    {
        if (Anulado)
        {
            throw new DomainException("El pago ya está anulado.");
        }

        Anulado = true;
        FechaAnulacionUtc = fechaAnulacionUtc;
        MotivoAnulacion = string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim();
    }
}
