namespace IGym.Application.Memberships.DTOs;

public sealed record MembresiaDto(
    int Id,
    int SocioId,
    string Socio,
    string Documento,
    int PlanId,
    string Plan,
    DateOnly Inicio,
    DateOnly Fin,
    string Estado,
    bool Vigente,
    decimal PrecioPagado,
    string Moneda,
    DateTime FechaCreacion);
