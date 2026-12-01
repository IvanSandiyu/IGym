using IGym.Application.Auth.DTOs;
using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Portal.LoginSocio;

public sealed class LoginSocioCommandHandler : IRequestHandler<LoginSocioCommand, Resultado<LoginResponse>>
{
    private readonly IApplicationDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IProveedorFechaHora _fechaHora;

    public LoginSocioCommandHandler(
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

    public async Task<Resultado<LoginResponse>> Handle(
        LoginSocioCommand request,
        CancellationToken cancellationToken)
    {
        var documento = Socio.NormalizarDocumento(request.Documento);

        var usuario = await _db.Usuarios
            .Include(u => u.Socio)
            .FirstOrDefaultAsync(
                u => u.Rol == RolUsuario.Socio &&
                     u.SocioId != null &&
                     u.Socio!.Documento == documento,
                cancellationToken);

        if (usuario is null ||
            usuario.Socio is null ||
            !_passwordHasher.Verificar(request.Password, usuario.PasswordHash))
        {
            return Resultado<LoginResponse>.Falla("DNI o contraseña incorrectos.", 401);
        }

        if (!usuario.Activo || !usuario.Socio.Activo)
        {
            return Resultado<LoginResponse>.Falla(
                "Tu acceso al portal está deshabilitado. Consultá en recepción.",
                403);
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
