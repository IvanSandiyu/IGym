using IGym.Application.Auth.DTOs;
using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Auth.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, Resultado<LoginResponse>>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IProveedorFechaHora _fechaHora;

    public LoginCommandHandler(
        IApplicationDbContext db,
        IPasswordHasher passwordHasher,
        IJwtTokenGenerator jwtTokenGenerator,
        IProveedorFechaHora fechaHora)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var nombreUsuario = Usuario.NormalizarNombreUsuario(request.NombreUsuario);

        var usuario = await _db.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, cancellationToken);

        // Los socios usan el portal y no deben poder iniciar sesión en el panel.
        if (usuario is null ||
            !usuario.Activo ||
            usuario.Rol == RolUsuario.Socio ||
            !_passwordHasher.Verificar(request.Password, usuario.PasswordHash))
        {
            return Resultado<LoginResponse>.Falla("Usuario o contraseña incorrectos.", 401);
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
