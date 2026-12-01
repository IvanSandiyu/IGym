using IGym.Domain.Common;
using IGym.Domain.Exceptions;
using IGym.Domain.ObjectValue;

namespace IGym.Domain.Entities;

/// <summary>
/// Persona habilitada para entrenar en el gimnasio.
/// </summary>
public class Socio : EntidadBase
{
    private Socio()
    {
    }

    public string Documento { get; private set; } = string.Empty;

    public string Nombre { get; private set; } = string.Empty;

    public string Apellido { get; private set; } = string.Empty;

    public string Telefono { get; private set; } = string.Empty;

    public Email? Email { get; private set; }

    public DateOnly FechaAlta { get; private set; }

    public bool Activo { get; private set; } = true;

    /// <summary>
    /// Indica si el socio es profesor del gimnasio (no abona cuota).
    /// </summary>
    public bool EsProfesor { get; private set; }

    public ICollection<Membresia> Membresias { get; private set; } = new List<Membresia>();

    public ICollection<Ingreso> Ingresos { get; private set; } = new List<Ingreso>();

    public ICollection<Rutina> Rutinas { get; private set; } = new List<Rutina>();

    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();

    public static Socio Crear(
        string documento,
        string nombre,
        string apellido,
        string telefono,
        DateOnly fechaAlta,
        Email? email = null)
    {
        var socio = new Socio
        {
            Documento = NormalizarDocumento(documento),
            FechaAlta = fechaAlta,
            Activo = true
        };

        socio.ActualizarDatos(nombre, apellido, telefono, email);
        return socio;
    }

    public void ActualizarDatos(string nombre, string apellido, string telefono, Email? email)
    {
        Nombre = ValidarTexto(nombre, "El nombre", 100);
        Apellido = ValidarTexto(apellido, "El apellido", 100);
        Telefono = ValidarTelefono(telefono);
        Email = email;
    }

    public void CambiarEstado(bool activo) => Activo = activo;

    public void MarcarComoProfesor(bool esProfesor) => EsProfesor = esProfesor;

    public Membresia? MembresiaActual(DateOnly hoy)
    {
        return Membresias
            .Where(m => m.EstaVigente(hoy))
            .OrderByDescending(m => m.Vigencia.Fin)
            .FirstOrDefault();
    }

    public Membresia ObtenerMembresiaVigente(DateOnly hoy)
    {
        return MembresiaActual(hoy)
            ?? throw new MembresiaVencidaException(Id, "El socio no tiene una membresía vigente.");
    }

    public static string NormalizarDocumento(string documento)
    {
        var limpio = new string((documento ?? string.Empty).Where(char.IsDigit).ToArray());

        if (limpio.Length is < 7 or > 8)
        {
            throw new DomainException("El DNI debe contener entre 7 y 8 dígitos.");
        }

        return limpio;
    }

    private static string ValidarTexto(string valor, string campo, int longitudMaxima)
    {
        var limpio = (valor ?? string.Empty).Trim();

        if (limpio.Length < 2)
        {
            throw new DomainException($"{campo} es obligatorio.");
        }

        if (limpio.Length > longitudMaxima)
        {
            throw new DomainException($"{campo} no puede superar los {longitudMaxima} caracteres.");
        }

        return limpio;
    }

    private static string ValidarTelefono(string telefono)
    {
        var limpio = (telefono ?? string.Empty).Trim();
        var digitos = limpio.Count(char.IsDigit);

        if (digitos < 6 || limpio.Length > 30 || !limpio.All(c => char.IsDigit(c) || c is '+' or '-' or ' ' or '(' or ')'))
        {
            throw new DomainException("El teléfono no es válido.");
        }

        return limpio;
    }
}
