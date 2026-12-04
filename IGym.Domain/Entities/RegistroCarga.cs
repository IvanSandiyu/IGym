using IGym.Domain.Common;
using IGym.Domain.Exceptions;

namespace IGym.Domain.Entities;

/// <summary>
/// Registro histórico de una carga (peso y repeticiones) de un ejercicio.
/// Se crea cada vez que el socio actualiza el peso o las repeticiones de su rutina.
/// </summary>
public class RegistroCarga : EntidadBase
{
    private RegistroCarga()
    {
    }

    public int SocioId { get; private set; }

    public Socio? Socio { get; private set; }

    public int? RutinaId { get; private set; }

    public int? RutinaEjercicioId { get; private set; }

    /// <summary>Nombre de la rutina al momento del registro, para conservarlo si se elimina.</summary>
    public string RutinaNombre { get; private set; } = string.Empty;

    public string EjercicioId { get; private set; } = string.Empty;

    public string Nombre { get; private set; } = string.Empty;

    public string Grupo { get; private set; } = string.Empty;

    public string Musculo { get; private set; } = string.Empty;

    public string Equipo { get; private set; } = string.Empty;

    public decimal Peso { get; private set; }

    public int Repeticiones { get; private set; }

    /// <summary>Volumen de la serie: peso por repeticiones.</summary>
    public decimal Volumen => decimal.Round(Peso * Repeticiones, 2);

    public static RegistroCarga Crear(
        int socioId,
        Rutina rutina,
        RutinaEjercicio ejercicio,
        decimal peso,
        int repeticiones)
    {
        if (socioId <= 0)
        {
            throw new DomainException("El socio es obligatorio.");
        }

        if (rutina is null)
        {
            throw new DomainException("La rutina es obligatoria.");
        }

        if (ejercicio is null)
        {
            throw new DomainException("El ejercicio es obligatorio.");
        }

        if (peso < 0 || peso > 10_000)
        {
            throw new DomainException("El peso debe estar entre 0 y 10.000 kg.");
        }

        if (repeticiones < 0 || repeticiones > 10_000)
        {
            throw new DomainException("Las repeticiones deben estar entre 0 y 10.000.");
        }

        return new RegistroCarga
        {
            SocioId = socioId,
            RutinaId = rutina.Id > 0 ? rutina.Id : null,
            RutinaEjercicioId = ejercicio.Id > 0 ? ejercicio.Id : null,
            RutinaNombre = rutina.Nombre,
            EjercicioId = ejercicio.EjercicioId,
            Nombre = ejercicio.Nombre,
            Grupo = ejercicio.Grupo,
            Musculo = ejercicio.Musculo,
            Equipo = ejercicio.Equipo,
            Peso = decimal.Round(peso, 2),
            Repeticiones = repeticiones
        };
    }
}
