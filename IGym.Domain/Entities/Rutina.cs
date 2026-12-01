using IGym.Domain.Common;
using IGym.Domain.Exceptions;

namespace IGym.Domain.Entities;

/// <summary>
/// Rutina personal de un socio, organizada como una carpeta (por ejemplo, "Lunes").
/// </summary>
public class Rutina : EntidadBase
{
    private Rutina()
    {
    }

    public int SocioId { get; private set; }

    public Socio? Socio { get; private set; }

    public string Nombre { get; private set; } = string.Empty;

    public ICollection<RutinaEjercicio> Ejercicios { get; private set; } = new List<RutinaEjercicio>();

    public static Rutina Crear(Socio socio, string nombre)
    {
        if (socio is null)
        {
            throw new DomainException("El socio es obligatorio.");
        }

        return new Rutina
        {
            SocioId = socio.Id,
            Socio = socio,
            Nombre = ValidarNombre(nombre)
        };
    }

    public void Renombrar(string nombre) => Nombre = ValidarNombre(nombre);

    public RutinaEjercicio AgregarEjercicio(
        string ejercicioId,
        string nombre,
        string grupo,
        string musculo,
        string equipo,
        string gifUrl,
        decimal peso,
        int repeticiones)
    {
        if (Ejercicios.Any(e => string.Equals(e.EjercicioId, ejercicioId, StringComparison.OrdinalIgnoreCase)))
        {
            throw new DomainException("El ejercicio ya está en la rutina.");
        }

        var ejercicio = RutinaEjercicio.Crear(
            this,
            ejercicioId,
            nombre,
            grupo,
            musculo,
            equipo,
            gifUrl,
            peso,
            repeticiones);

        Ejercicios.Add(ejercicio);
        return ejercicio;
    }

    public void QuitarEjercicio(RutinaEjercicio ejercicio) => Ejercicios.Remove(ejercicio);

    private static string ValidarNombre(string nombre)
    {
        var limpio = (nombre ?? string.Empty).Trim();

        if (limpio.Length is < 1 or > 60)
        {
            throw new DomainException("El nombre de la rutina debe tener entre 1 y 60 caracteres.");
        }

        return limpio;
    }
}
