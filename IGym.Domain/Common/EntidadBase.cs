namespace IGym.Domain.Common;

/// <summary>
/// Clase base para todas las entidades del dominio.
/// </summary>
public abstract class EntidadBase : IAuditable
{
    public int Id { get; protected set; }

    public DateTime FechaCreacion { get; set; }

    public DateTime? FechaModificacion { get; set; }
}
