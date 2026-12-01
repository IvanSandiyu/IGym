using IGym.Application.Memberships.DTOs;

namespace IGym.Application.Portal.DTOs;

/// <summary>
/// Datos que ve el socio en su portal: sus datos personales y el estado de su
/// membresía actual o de la próxima si ya pagó por anticipado.
/// </summary>
public sealed record SocioPortalDto(
    int Id,
    string Documento,
    string Nombre,
    string Apellido,
    string NombreCompleto,
    string Telefono,
    DateOnly FechaAlta,
    bool Activo,
    MembresiaResumenDto? MembresiaActual,
    MembresiaResumenDto? MembresiaProgramada,
    bool DebeCambiarPassword);
