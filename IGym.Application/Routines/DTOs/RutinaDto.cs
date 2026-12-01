namespace IGym.Application.Routines.DTOs;

/// <summary>
/// Rutina personal de un socio, organizada como una carpeta.
/// </summary>
public sealed record RutinaDto(
    int Id,
    string Nombre,
    int TotalEjercicios,
    IReadOnlyList<RutinaEjercicioDto> Ejercicios);

/// <summary>
/// Ejercicio dentro de una rutina personal, con el peso y las repeticiones registradas.
/// </summary>
public sealed record RutinaEjercicioDto(
    int Id,
    string EjercicioId,
    string Nombre,
    string Grupo,
    string Musculo,
    string Equipo,
    string GifUrl,
    decimal Peso,
    int Repeticiones);
