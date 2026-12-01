using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Portal.CambiarPasswordSocio;

public sealed class CambiarPasswordSocioCommandHandler
    : IRequestHandler<CambiarPasswordSocioCommand, Resultado>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;
    private readonly IPasswordHasher _passwordHasher;

    public CambiarPasswordSocioCommandHandler(
        IApplicationDbContext db,
        ICurrentUserService usuarioActual,
        IPasswordHasher passwordHasher)
    {
        _db = db;
        _usuarioActual = usuarioActual;
        _passwordHasher = passwordHasher;
    }

    public async Task<Resultado> Handle(
        CambiarPasswordSocioCommand request,
        CancellationToken cancellationToken)
    {
        if (_usuarioActual.UsuarioId is not { } usuarioId)
        {
            return Resultado.Falla("No hay un socio autenticado.", 401);
        }

        var usuario = await _db.Usuarios
            .Include(u => u.Socio)
            .FirstOrDefaultAsync(
                u => u.Id == usuarioId && u.Rol == RolUsuario.Socio,
                cancellationToken);

        if (usuario?.Socio is null)
        {
            return Resultado.Falla("El socio no existe o está inactivo.", 401);
        }

        if (!usuario.Activo || !usuario.Socio.Activo)
        {
            return Resultado.Falla("Tu acceso al portal está deshabilitado. Consultá en recepción.", 403);
        }

        if (!_passwordHasher.Verificar(request.PasswordActual, usuario.PasswordHash))
        {
            return Resultado.Falla("La contraseña actual no es correcta.", 400);
        }

        if (string.Equals(request.PasswordNueva, usuario.Socio.Documento, StringComparison.Ordinal))
        {
            return Resultado.Falla("La nueva contraseña no puede ser tu DNI.", 400);
        }

        if (_passwordHasher.Verificar(request.PasswordNueva, usuario.PasswordHash))
        {
            return Resultado.Falla("La nueva contraseña debe ser distinta de la actual.", 400);
        }

        usuario.CambiarPassword(_passwordHasher.Hashear(request.PasswordNueva));
        await _db.SaveChangesAsync(cancellationToken);

        return Resultado.Ok();
    }
}
