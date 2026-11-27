using IGym.Application.Members.DTOs;
using IGym.Application.Memberships.DTOs;

namespace IGym.Application.Checkins.DTOs;

public sealed record IngresoDto(
    int Id,
    DateTime FechaHora,
    bool Autorizado,
    string? MotivoRechazo,
    string DocumentoIngresado,
    int? SocioId,
    string? Socio,
    int? MembresiaId);

public sealed record RegistrarIngresoResultadoDto(
    int IngresoId,
    bool Autorizado,
    string Mensaje,
    SocioDto? Socio,
    MembresiaResumenDto? Membresia,
    DateTime? UltimoIngresoUtc,
    DateTime? ProximoIngresoUtc);
