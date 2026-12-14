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

        if (!await db.Usuarios.AnyAsync(u => u.Rol == RolUsuario.Kiosco, cancellationToken))
        {
            var nombreKiosco = configuration["Kiosco:Usuario"] ?? "kiosco";
            var passwordKiosco = configuration["Kiosco:Password"];
            var nombreCompletoKiosco = configuration["Kiosco:NombreCompleto"] ?? "Kiosco";

            if (string.IsNullOrWhiteSpace(passwordKiosco))
            {
                logger.LogWarning(
                    "No se creó el usuario de kiosco. Configure Kiosco:Password (variable Kiosco__Password) para habilitarlo.");
            }
            else if (!await db.Usuarios.AnyAsync(u => u.NombreUsuario == nombreKiosco, cancellationToken))
            {
                var usuarioKiosco = Usuario.Crear(
                    nombreKiosco,
                    nombreCompletoKiosco,
                    hasher.Hashear(passwordKiosco),
                    RolUsuario.Kiosco);

                db.Usuarios.Add(usuarioKiosco);
                logger.LogInformation("Usuario de kiosco creado: {Usuario}", usuarioKiosco.NombreUsuario);
            }
        }

        if (!await db.Planes.AnyAsync(cancellationToken))
        {
            var plan = PlanMembresia.Crear("Cuota mensual", Dinero.Crear(40_000m), 30);
            db.Planes.Add(plan);
            logger.LogInformation("Plan inicial creado: {Plan} ({Precio})", plan.Nombre, plan.Precio);
        }

        // Los socios que ya tenían pagos antes de existir el portal reciben su
        // acceso en el primer arranque con esta versión. Solo se procesan los que
        // todavía no tienen usuario, para no recorrer toda la tabla en cada inicio.
        var sociosConPagoSinAcceso = await db.Socios
            .Where(s => s.Membresias.Any() &&
                        !db.Usuarios.Any(u => u.SocioId == s.Id))
            .ToListAsync(cancellationToken);

        var accesosCreados = 0;

        foreach (var socio in sociosConPagoSinAcceso)
        {
            var nombreUsuario = Usuario.NombreUsuarioSocio(socio.Documento);

            if (await db.Usuarios.AnyAsync(u => u.NombreUsuario == nombreUsuario, cancellationToken))
            {
                continue;
            }

            db.Usuarios.Add(Usuario.CrearParaSocio(socio, hasher.Hashear(socio.Documento)));
            accesosCreados++;
        }

        if (accesosCreados > 0)
        {
            logger.LogInformation(
                "Accesos al portal creados para {Cantidad} socios existentes.",
                accesosCreados);
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
