namespace IGym.Application.Common.Interfaces;

/// <summary>
/// Servicio que identifica el tipo de equipo de gimnasio a partir de una imagen.
/// </summary>
public interface IVisionService
{
    /// <summary>
    /// Devuelve el identificador del equipo reconocido (uno de los valores del
    /// catálogo) o null si no se pudo determinar.
    /// </summary>
    Task<string?> IdentificarEquipoAsync(
        byte[] imagen,
        string mimeType,
        CancellationToken cancellationToken = default);
}
