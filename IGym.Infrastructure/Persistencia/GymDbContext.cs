using IGym.Application.Common.Interfaces;
using IGym.Domain.Common;
using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace IGym.Infrastructure.Persistencia;

public class GymDbContext : DbContext, IApplicationDbContext
{
    private readonly TimeProvider _timeProvider;

    public GymDbContext(DbContextOptions<GymDbContext> options, TimeProvider timeProvider)
        : base(options)
    {
        _timeProvider = timeProvider;
    }

    public DbSet<Socio> Socios => Set<Socio>();

    public DbSet<Membresia> Membresias => Set<Membresia>();

    public DbSet<PlanMembresia> Planes => Set<PlanMembresia>();

    public DbSet<Pago> Pagos => Set<Pago>();

    public DbSet<Ingreso> Ingresos => Set<Ingreso>();

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Rutina> Rutinas => Set<Rutina>();

    public DbSet<RutinaEjercicio> RutinaEjercicios => Set<RutinaEjercicio>();

    public DbSet<RegistroCarga> RegistrosCarga => Set<RegistroCarga>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
        AplicarUtc(modelBuilder);
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AplicarAuditoria();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// SQLite no conserva el tipo DateTimeKind. Al leer, marcamos las fechas como UTC
    /// para que la API las serialice con el sufijo Z.
    /// </summary>
    private static void AplicarUtc(ModelBuilder modelBuilder)
    {
        foreach (var propiedad in modelBuilder.Model.GetEntityTypes().SelectMany(t => t.GetProperties()))
        {
            if (propiedad.ClrType == typeof(DateTime))
            {
                propiedad.SetValueConverter(new ValueConverter<DateTime, DateTime>(
                    v => v,
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc)));
            }
            else if (propiedad.ClrType == typeof(DateTime?))
            {
                propiedad.SetValueConverter(new ValueConverter<DateTime?, DateTime?>(
                    v => v,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v));
            }
        }
    }

    private void AplicarAuditoria()
    {
        var ahoraUtc = _timeProvider.GetUtcNow().UtcDateTime;

        foreach (var entrada in ChangeTracker.Entries<IAuditable>())
        {
            switch (entrada.State)
            {
                case EntityState.Added:
                    entrada.Entity.FechaCreacion = ahoraUtc;
                    break;
                case EntityState.Modified:
                    entrada.Entity.FechaModificacion = ahoraUtc;
                    break;
            }
        }
    }
}
