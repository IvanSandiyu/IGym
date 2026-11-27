using IGym.Domain.Common;
using IGym.Domain.Exceptions;
using IGym.Domain.ObjectValue;

namespace IGym.Domain.Entities;

/// <summary>
/// Plan comercial que define el precio y la duración de una membresía.
/// </summary>
public class PlanMembresia : EntidadBase
{
    private PlanMembresia()
    {
    }

    public string Nombre { get; private set; } = string.Empty;

    public Dinero Precio { get; private set; } = null!;

    public int DuracionDias { get; private set; }

    public bool Activo { get; private set; } = true;

    public static PlanMembresia Crear(string nombre, Dinero precio, int duracionDias)
    {
        var plan = new PlanMembresia { Activo = true };
        plan.Actualizar(nombre, precio, duracionDias);
        return plan;
    }

    public void Actualizar(string nombre, Dinero precio, int duracionDias)
    {
        var nombreLimpio = (nombre ?? string.Empty).Trim();

        if (nombreLimpio.Length < 3 || nombreLimpio.Length > 100)
        {
            throw new DomainException("El nombre del plan debe tener entre 3 y 100 caracteres.");
        }

        if (precio is null || precio.EsCero)
        {
            throw new DomainException("El precio del plan debe ser mayor a cero.");
        }

        if (duracionDias <= 0 || duracionDias > 366)
        {
            throw new DomainException("La duración del plan debe estar entre 1 y 366 días.");
        }

        Nombre = nombreLimpio;
        Precio = precio;
        DuracionDias = duracionDias;
    }

    public void CambiarEstado(bool activo) => Activo = activo;
}
