namespace IGym.Application.Routines.DTOs;

/// <summary>
/// Registro histórico de peso y repeticiones de un ejercicio.
/// </summary>
public sealed record RegistroCargaDto(
    int Id,
    string EjercicioId,
    string Nombre,
    string Grupo,
    string Musculo,
    string Equipo,
    string RutinaNombre,
    decimal Peso,
    int Repeticiones,
    decimal Volumen,
    DateTime Fecha,
    DateTime FechaLocal);

/// <summary>
/// Totales del período consultado en el historial de cargas.
/// </summary>
public sealed record ResumenHistorialDto(
    int TotalRegistros,
    decimal PesoMaximo,
    decimal VolumenTotal,
    int RepeticionesTotales,
    int DiasEntrenados,
    string? EjercicioFavorito);

/// <summary>
/// Ejercicio disponible para filtrar el historial.
/// </summary>
public sealed record EjercicioHistorialDto(string EjercicioId, string Nombre);

/// <summary>
/// Historial de cargas del socio con sus totales y los ejercicios disponibles para filtrar.
/// </summary>
public sealed record HistorialCargasDto(
    IReadOnlyList<RegistroCargaDto> Registros,
    ResumenHistorialDto Resumen,
    IReadOnlyList<EjercicioHistorialDto> Ejercicios);
