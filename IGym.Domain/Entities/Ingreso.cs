using IGym.Domain.Common;
using IGym.Domain.Enums;
using IGym.Domain.Exceptions;

namespace IGym.Domain.Entities;

/// <summary>
/// Intento de ingreso al gimnasio. Se registra tanto si fue autorizado como si fue rechazado.
/// </summary>
public class Ingreso : EntidadBase
{
    private Ingreso()
    {
    }

    public int? SocioId { get; private set; }

    public Socio? Socio { get; private set; }

    public int? MembresiaId { get; private set; }

    public Membresia? Membresia { get; private set; }

    public string DocumentoIngresado { get; private set; } = string.Empty;

    public DateTime FechaHora { get; private set; }

    public bool Autorizado { get; private set; }

    public MotivoRechazoIngreso? MotivoRechazo { get; private set; }

    public int? RegistradoPorUsuarioId { get; private set; }

    public static Ingreso CrearAutorizado(
        Socio socio,
        Membresia membresia,
        DateTime fechaHoraUtc,
        int? registradoPorUsuarioId = null)
    {
        if (socio is null || membresia is null)
        {
            throw new DomainException("El socio y la membresía son obligatorios para autorizar un ingreso.");
        }

        return new Ingreso
        {
            SocioId = socio.Id,
            Socio = socio,
            MembresiaId = membresia.Id,
            Membresia = membresia,
            DocumentoIngresado = socio.Documento,
            FechaHora = fechaHoraUtc,
            Autorizado = true,
            RegistradoPorUsuarioId = registradoPorUsuarioId
        };
    }

    public static Ingreso CrearRechazado(
        Socio? socio,
        string documentoIngresado,
        MotivoRechazoIngreso motivo,
        DateTime fechaHoraUtc,
        int? registradoPorUsuarioId = null)
    {
        return new Ingreso
        {
            SocioId = socio?.Id,
            Socio = socio,
            DocumentoIngresado = new string((documentoIngresado ?? string.Empty).Where(char.IsDigit).ToArray()),
            FechaHora = fechaHoraUtc,
            Autorizado = false,
            MotivoRechazo = motivo,
            RegistradoPorUsuarioId = registradoPorUsuarioId
        };
    }
}
