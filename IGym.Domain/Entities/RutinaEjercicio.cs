using IGym.Domain.Common;
using IGym.Domain.Exceptions;

namespace IGym.Domain.Entities;

/// <summary>
/// Ejercicio dentro de una rutina personal, con el peso y las repeticiones
/// que el socio registró.
/// </summary>
public class RutinaEjercicio : EntidadBase
{
    private RutinaEjercicio()
    {
    }

    public int RutinaId { get; private set; }

    public Rutina? Rutina { get; private set; }

    /// <summary>Identificador del ejercicio en el catálogo estático del front.</summary>
    public string EjercicioId { get; private set; } = string.Empty;

    public string Nombre { get; private set; } = string.Empty;

    public string Grupo { get; private set; } = string.Empty;

    public string Musculo { get; private set; } = string.Empty;

    public string Equipo { get; private set; } = string.Empty;

    public string GifUrl { get; private set; } = string.Empty;

    public decimal Peso { get; private set; }

    public int Repeticiones { get; private set; }

    public static RutinaEjercicio Crear(
        Rutina rutina,
        string ejercicioId,
        string nombre,
        string grupo,
        string musculo,
        string equipo,
        string gifUrl,
        decimal peso,
        int repeticiones)
    {
        if (rutina is null)
        {
            throw new DomainException("La rutina es obligatoria.");
        }

        var item = new RutinaEjercicio
        {
            Rutina = rutina,
            EjercicioId = ValidarTexto(ejercicioId, "El identificador del ejercicio", 100),
            Nombre = ValidarTexto(nombre, "El nombre del ejercicio", 150),
            Grupo = Limpiar(grupo, 50),
            Musculo = Limpiar(musculo, 80),
            Equipo = Limpiar(equipo, 80),
            GifUrl = Limpiar(gifUrl, 500)
        };

        item.ActualizarCarga(peso, repeticiones);
        return item;
    }

    public void ActualizarCarga(decimal peso, int repeticiones)
    {
        if (peso < 0 || peso > 10_000)
        {
            throw new DomainException("El peso debe estar entre 0 y 10.000 kg.");
        }

        if (repeticiones < 0 || repeticiones > 10_000)
        {
            throw new DomainException("Las repeticiones deben estar entre 0 y 10.000.");
        }

        Peso = decimal.Round(peso, 2);
        Repeticiones = repeticiones;
    }

    private static string ValidarTexto(string valor, string campo, int maximo)
    {
        var limpio = (valor ?? string.Empty).Trim();

        if (limpio.Length is < 1 || limpio.Length > maximo)
        {
            throw new DomainException($"{campo} es obligatorio y no puede superar los {maximo} caracteres.");
        }

        return limpio;
    }

    private static string Limpiar(string? valor, int maximo)
    {
        var limpio = (valor ?? string.Empty).Trim();
        return limpio.Length > maximo ? limpio[..maximo] : limpio;
    }
}
