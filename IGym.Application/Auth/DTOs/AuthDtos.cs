namespace IGym.Application.Auth.DTOs;

public sealed record UsuarioDto(
    int Id,
    string NombreUsuario,
    string NombreCompleto,
    string Rol);

public sealed record LoginResponse(
    string Token,
    DateTime ExpiraUtc,
    UsuarioDto Usuario);
