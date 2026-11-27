namespace IGym.Application.Memberships.DTOs;

public sealed record MembresiaResumenDto(
    int Id,
    int PlanId,
    string Plan,
    DateOnly Inicio,
    DateOnly Fin,
    string Estado,
    bool Vigente,
    decimal Precio,
    string Moneda);
