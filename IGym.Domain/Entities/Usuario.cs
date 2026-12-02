using IGym.Domain.Common;
using IGym.Domain.Enums;
using IGym.Domain.Exceptions;

namespace IGym.Domain.Entities;

/// <summary>
/// Usuario que opera el sistema (administración o recepción) o accede al
/// portal de socios.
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

    /// <summary>
    /// Socio vinculado cuando el usuario pertenece al portal de socios.
    /// </summary>
    public int? SocioId { get; private set; }

    public Socio? Socio { get; private set; }

    /// <summary>
    /// Fuerza el cambio de contraseña en el primer acceso al portal.
    /// </summary>
    public bool DebeCambiarPassword { get; private set; }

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

    /// <summary>
    /// Crea el acceso al portal para un socio. La contraseña inicial la define
    /// quien llama al método (el DNI del socio) y se obliga a cambiarla.
    /// </summary>
    public static Usuario CrearParaSocio(Socio socio, string passwordHash)
    {
        if (socio is null)
        {
            throw new DomainException("El socio es obligatorio.");
        }

        var usuario = Crear(
            NombreUsuarioSocio(socio.Documento),
            socio.NombreCompleto,
            passwordHash,
            RolUsuario.Socio);

        usuario.SocioId = socio.Id;
        usuario.Socio = socio;
        usuario.DebeCambiarPassword = true;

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
        DebeCambiarPassword = false;
    }

    /// <summary>
    /// Restablece la contraseña a un valor inicial (normalmente el DNI) y obliga
    /// al usuario a cambiarla en el próximo ingreso.
    /// </summary>
    public void RestablecerPassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("La contraseña es obligatoria.");
        }

        PasswordHash = passwordHash;
        DebeCambiarPassword = true;
    }

    /// <summary>
    /// Actualiza el hash de la contraseña sin alterar el flag de cambio obligatorio.
    /// Se usa para re-hashear con más iteraciones al iniciar sesión.
    /// </summary>
    public void ActualizarHash(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new DomainException("La contraseña es obligatoria.");
        }

        PasswordHash = passwordHash;
    }

    /// <summary>
    /// Nombre interno del usuario del portal. El socio inicia sesión con su DNI,
    /// no con este valor.
    /// </summary>
    public static string NombreUsuarioSocio(string documento) =>
        $"socio-{(documento ?? string.Empty).Trim()}";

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
