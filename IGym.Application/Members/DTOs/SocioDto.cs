using IGym.Application.Memberships.DTOs;

namespace IGym.Application.Members.DTOs;

public sealed record SocioDto(
    int Id,
    string Documento,
    string Nombre,
    string Apellido,
    string NombreCompleto,
    string Telefono,
    string? Email,
    DateOnly FechaAlta,
    bool Activo,
    bool EsProfesor,
    MembresiaResumenDto? MembresiaActual);
