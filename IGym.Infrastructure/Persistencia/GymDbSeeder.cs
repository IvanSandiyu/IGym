using IGym.Application.Common.Interfaces;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using IGym.Domain.ObjectValue;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace IGym.Infrastructure.Persistencia;

/// <summary>
/// Crea los datos mínimos para que la API sea utilizable: usuario administrador y cuota mensual.
/// </summary>
public static class GymDbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var db = services.GetRequiredService<GymDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher>();
        var configuration = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(GymDbSeeder));

        if (!await db.Usuarios.AnyAsync(cancellationToken))
        {
            var nombreUsuario = configuration["Admin:Usuario"] ?? "admin";
            var password = configuration["Admin:Password"];
            var nombreCompleto = configuration["Admin:NombreCompleto"] ?? "Administrador";

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Configure Admin:Password mediante User Secrets o la variable de entorno Admin__Password antes de crear el usuario inicial.");
            }

            var usuario = Usuario.Crear(
                nombreUsuario,
                nombreCompleto,
                hasher.Hashear(password),
                RolUsuario.Administrador);

            db.Usuarios.Add(usuario);
            logger.LogInformation("Usuario administrador inicial creado: {Usuario}", usuario.NombreUsuario);
        }

        if (!await db.Planes.AnyAsync(cancellationToken))
        {
            var plan = PlanMembresia.Crear("Cuota mensual", Dinero.Crear(40_000m), 30);
            db.Planes.Add(plan);
            logger.LogInformation("Plan inicial creado: {Plan} ({Precio})", plan.Nombre, plan.Precio);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
