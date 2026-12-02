using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace IGym.Application.Members.RestablecerPasswordSocio;

public sealed class RestablecerPasswordSocioCommandHandler
    : IRequestHandler<RestablecerPasswordSocioCommand, Resultado>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IMemoryCache _cache;

    public RestablecerPasswordSocioCommandHandler(
        IApplicationDbContext db,
        IPasswordHasher passwordHasher,
        IMemoryCache cache)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _cache = cache;
    }

    public async Task<Resultado> Handle(
        RestablecerPasswordSocioCommand request,
        CancellationToken cancellationToken)
    {
        var socio = await _db.Socios
            .FirstOrDefaultAsync(s => s.Id == request.SocioId, cancellationToken);

        if (socio is null)
        {
            return Resultado.Falla("El socio no existe.", 404);
        }

        var hashInicial = _passwordHasher.Hashear(socio.Documento);

        var usuario = await _db.Usuarios
            .FirstOrDefaultAsync(
                u => u.SocioId == socio.Id && u.Rol == RolUsuario.Socio,
                cancellationToken);

        if (usuario is null)
        {
            // Si todavía no había ingresado nunca al portal, creamos el acceso
            // con la contraseña inicial.
            _db.Usuarios.Add(Usuario.CrearParaSocio(socio, hashInicial));
        }
        else
        {
            usuario.RestablecerPassword(hashInicial);
        }

        // Si el socio venía bloqueado por intentos fallidos, liberamos el bloqueo.
        _cache.Remove($"portal-login-bloqueo:{socio.Documento}");

        await _db.SaveChangesAsync(cancellationToken);

        return Resultado.Ok();
    }
}
