namespace IGym.Application.Memberships.DTOs;

public sealed record PlanDto(
    int Id,
    string Nombre,
    decimal Precio,
    string Moneda,
    int DuracionDias,
    bool Activo);
