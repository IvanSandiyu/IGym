namespace IGym.Application.Common.Interfaces;

/// <summary>
/// Usuario autenticado en la solicitud actual.
/// </summary>
public interface ICurrentUserService
{
    int? UsuarioId { get; }

    string? NombreUsuario { get; }

    bool EstaAutenticado { get; }
}
