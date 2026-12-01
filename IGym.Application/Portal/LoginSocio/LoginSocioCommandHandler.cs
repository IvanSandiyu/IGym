using IGym.Application.Auth.DTOs;
using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace IGym.Application.Portal.LoginSocio;

public sealed class LoginSocioCommandHandler : IRequestHandler<LoginSocioCommand, Resultado<LoginResponse>>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IProveedorFechaHora _fechaHora;
    private readonly IMemoryCache _cache;

    public LoginSocioCommandHandler(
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

    public async Task<Resultado<LoginResponse>> Handle(
        LoginSocioCommand request,
        CancellationToken cancellationToken)
    {
        string documento;

        try
        {
            documento = Socio.NormalizarDocumento(request.Documento);
        }
        catch
        {
            return Resultado<LoginResponse>.Falla("DNI o contraseña incorrectos.", 401);
        }

        var claveBloqueo = $"portal-login-bloqueo:{documento}";

        if (_cache.TryGetValue(claveBloqueo, out int intentos) && intentos >= MaxIntentos)
        {
            return Resultado<LoginResponse>.Falla(
                "Demasiados intentos fallidos. Intente nuevamente en unos minutos.",
                423);
        }

        var usuario = await _db.Usuarios
            .Include(u => u.Socio)
            .FirstOrDefaultAsync(
                u => u.Rol == RolUsuario.Socio &&
                     u.SocioId != null &&
                     u.Socio!.Documento == documento,
                cancellationToken);

        var hashAVerificar = usuario?.PasswordHash ?? _passwordHasher.HashFalso;

        if (usuario is null ||
            usuario.Socio is null ||
            !_passwordHasher.Verificar(request.Password, hashAVerificar))
        {
            var actuales = _cache.GetOrCreate(claveBloqueo, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TiempoBloqueo;
                return 0;
            });

            _cache.Set(claveBloqueo, actuales + 1, TiempoBloqueo);

            return Resultado<LoginResponse>.Falla("DNI o contraseña incorrectos.", 401);
        }

        if (!usuario.Activo || !usuario.Socio.Activo)
        {
            return Resultado<LoginResponse>.Falla(
                "Tu acceso al portal está deshabilitado. Consultá en recepción.",
                403);
        }

        _cache.Remove(claveBloqueo);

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
