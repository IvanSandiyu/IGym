using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace IGym.Application.Common.Interfaces;

/// <summary>
/// Acceso a la persistencia desde la capa de aplicación sin depender de EF Core directamente en los handlers.
/// </summary>
public interface IApplicationDbContext
{
    DatabaseFacade Database { get; }

    ChangeTracker ChangeTracker { get; }

    DbSet<Socio> Socios { get; }

    DbSet<Membresia> Membresias { get; }

    DbSet<PlanMembresia> Planes { get; }

    DbSet<Pago> Pagos { get; }

    DbSet<Ingreso> Ingresos { get; }

    DbSet<Usuario> Usuarios { get; }

    DbSet<Rutina> Rutinas { get; }

    DbSet<RutinaEjercicio> RutinaEjercicios { get; }

    DbSet<RegistroCarga> RegistrosCarga { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
