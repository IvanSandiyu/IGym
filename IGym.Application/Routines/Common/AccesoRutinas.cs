using IGym.Application.Common.Interfaces;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Routines.Common;

internal static class AccesoRutinas
{
    public static async Task<int?> ObtenerSocioIdAsync(
        this IApplicationDbContext db,
        ICurrentUserService usuarioActual,
        CancellationToken cancellationToken)
    {
        if (usuarioActual.UsuarioId is not { } usuarioId)
        {
            return null;
        }

        return await db.Usuarios
            .Where(u => u.Id == usuarioId && u.Rol == RolUsuario.Socio)
            .Select(u => u.SocioId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public static async Task<Rutina?> ObtenerRutinaAsync(
        this IApplicationDbContext db,
        int rutinaId,
        int socioId,
        CancellationToken cancellationToken)
    {
        return await db.Rutinas
            .Include(r => r.Ejercicios)
            .FirstOrDefaultAsync(
                r => r.Id == rutinaId && r.SocioId == socioId,
                cancellationToken);
    }
}
