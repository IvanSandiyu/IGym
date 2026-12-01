using IGym.Application.Auth.DTOs;
using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Auth.Me;

public sealed class ObtenerUsuarioActualQueryHandler : IRequestHandler<ObtenerUsuarioActualQuery, Resultado<UsuarioDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;

    public ObtenerUsuarioActualQueryHandler(IApplicationDbContext db, ICurrentUserService usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado<UsuarioDto>> Handle(ObtenerUsuarioActualQuery request, CancellationToken cancellationToken)
    {
        if (_usuarioActual.UsuarioId is not { } usuarioId)
        {
            return Resultado<UsuarioDto>.Falla("No hay un usuario autenticado.", 401);
        }

        var usuario = await _db.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == usuarioId, cancellationToken);

        if (usuario is null || !usuario.Activo)
        {
            return Resultado<UsuarioDto>.Falla("El usuario no existe o está inactivo.", 401);
        }

        return Resultado<UsuarioDto>.Ok(
            new UsuarioDto(
                usuario.Id,
                usuario.NombreUsuario,
                usuario.NombreCompleto,
                usuario.Rol.ToString(),
                usuario.DebeCambiarPassword));
    }
}
