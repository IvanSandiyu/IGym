using IGym.Application.Auth.DTOs;
using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace IGym.Application.Auth.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Resultado<LoginResponse>>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IProveedorFechaHora _fechaHora;
    private readonly IMemoryCache _cache;

    public LoginCommandHandler(
        IApplicationDbContext db,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IProveedorFechaHora fechaHora,
        IMemoryCache cache)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _fechaHora = fechaHora;
        _cache = cache;
    }

    private const int MaxIntentos = 5;
    private static readonly TimeSpan TiempoBloqueo = TimeSpan.FromMinutes(15);

    public async Task<Resultado<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var nombreUsuario = Usuario.NormalizarNombreUsuario(request.NombreUsuario);
        var claveBloqueo = $"login-bloqueo:{nombreUsuario}";

        if (_cache.TryGetValue(claveBloqueo, out int intentos) && intentos >= MaxIntentos)
        {
            return Resultado<LoginResponse>.Falla(
                "Demasiados intentos fallidos. Intente nuevamente en unos minutos.",
                423);
        }

        var usuario = await _db.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, cancellationToken);

        // Igualamos los tiempos de respuesta para no filtrar qué usuarios existen.
        var hashAVerificar = usuario?.PasswordHash ?? _passwordHasher.HashFalso;

        // Los socios usan el portal y no deben poder iniciar sesión en el panel.
        if (usuario is null ||
            !usuario.Activo ||
            usuario.Rol == RolUsuario.Socio ||
            !_passwordHasher.Verificar(request.Password, hashAVerificar))
        {
            var actuales = _cache.GetOrCreate(claveBloqueo, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TiempoBloqueo;
                return 0;
            });

            _cache.Set(claveBloqueo, actuales + 1, TiempoBloqueo);

            return Resultado<LoginResponse>.Falla("Usuario o contraseña incorrectos.", 401);
        }

        // Éxito: limpiamos el contador.
        _cache.Remove(claveBloqueo);

        // Re-hashear con más iteraciones si el hash es antiguo.
        if (_passwordHasher.NecesitaRehash(usuario.PasswordHash))
        {
            usuario.ActualizarHash(_passwordHasher.Hashear(request.Password));
        }

        usuario.RegistrarAcceso(_fechaHora.AhoraUtc);
        await _db.SaveChangesAsync(cancellationToken);

        var (token, expiraUtc) = _jwtTokenGenerator.Generar(usuario);

        var respuesta = new LoginResponse(
            token,
            expiraUtc,
            new UsuarioDto(
                usuario.Id,
                usuario.NombreUsuario,
                usuario.NombreCompleto,
                usuario.Rol.ToString(),
                usuario.DebeCambiarPassword));

        return Resultado<LoginResponse>.Ok(respuesta);
    }
}
