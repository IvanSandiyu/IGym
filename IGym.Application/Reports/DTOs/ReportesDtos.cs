namespace IGym.Application.Reports.DTOs;

public sealed record ResumenGeneralDto(
    int SociosTotal,
    int SociosActivos,
    int SociosSinMembresia,
    int MembresiasActivas,
    int MembresiasVencidas,
    int IngresosHoy,
    int IngresosRechazadosHoy,
    decimal RecaudacionMes,
    int PagosMes,
    string Moneda);

public sealed record RecaudacionPorDiaDto(
    DateOnly Fecha,
    int CantidadPagos,
    decimal Total);

public sealed record RecaudacionPorMedioDto(
    string MedioPago,
    int CantidadPagos,
    decimal Total);

public sealed record RecaudacionDto(
    DateOnly Desde,
    DateOnly Hasta,
    decimal Total,
    int CantidadPagos,
    string Moneda,
    IReadOnlyList<RecaudacionPorDiaDto> PorDia,
    IReadOnlyList<RecaudacionPorMedioDto> PorMedio);
