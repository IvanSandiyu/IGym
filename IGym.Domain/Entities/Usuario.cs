using IGym.Domain.Common;
using IGym.Domain.Enums;
using IGym.Domain.Exceptions;

namespace IGym.Domain.Entities;

/// <summary>
/// Usuario que opera el sistema (administración o recepción).
/// </summary>
public class Usuario : EntidadBase
{
    private Usuario()
    {
    }

    public string NombreUsuario { get; private set; } = string.Empty;

    public string NombreCompleto { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public RolUsuario Rol { get; private set; }

    public bool Activo { get; private set; } = true;

    public DateTime? UltimoAccesoUtc { get; private set; }

    public static Usuario Crear(
        string nombreUsuario,
        string nombreCompleto,
        string passwordHash,
        RolUsuario rol)
    {
        var usuario = new Usuario
        {
            NombreUsuario = NormalizarNombreUsuario(nombreUsuario),
            NombreCompleto = (nombreCompleto ?? string.Empty).Trim(),
            PasswordHash = passwordHash ?? string.Empty,
            Rol = rol,
            Activo = true
        };

        if (usuario.NombreCompleto.Length < 3)
        {
            throw new DomainException("El nombre completo del usuario es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(usuario.PasswordHash))
        {
            throw new DomainException("La contraseña del usuario es obligatoria.");
        }

        return usuario;
    }

    public void RegistrarAcceso(DateTime fechaUtc) => UltimoAccesoUtc = fechaUtc;

    public void CambiarPassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("La contraseña es obligatoria.");
        }

        PasswordHash = passwordHash;
    }

    public void CambiarEstado(bool activo) => Activo = activo;

    public static string NormalizarNombreUsuario(string nombreUsuario)
    {
        var normalizado = (nombreUsuario ?? string.Empty).Trim().ToLowerInvariant();

        if (normalizado.Length is < 3 or > 50)
        {
            throw new DomainException("El nombre de usuario debe tener entre 3 y 50 caracteres.");
        }

        return normalizado;
    }
}
