namespace IGym.Domain.Common;

/// <summary>
/// Marca las entidades cuyas fechas de creación y modificación deben completarse automáticamente.
/// </summary>
public interface IAuditable
{
    DateTime FechaCreacion { get; set; }

    DateTime? FechaModificacion { get; set; }
}
