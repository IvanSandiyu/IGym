namespace IGym.Application.Auth.DTOs;

public sealed record UsuarioDto(
    int Id,
    string NombreUsuario,
    string NombreCompleto,
    string Rol,
    bool DebeCambiarPassword = false);

public sealed record LoginResponse(
    string Token,
    DateTime ExpiraUtc,
    UsuarioDto Usuario);
