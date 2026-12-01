namespace IGym.Application.Routines.EscanearMaquina;

/// <summary>
/// Resultado del escaneo de una máquina: equipo identificado y su nombre.
/// </summary>
public sealed record EscanearMaquinaDto(
    string Equipo,
    string EquipoNombre,
    string? Descripcion);
