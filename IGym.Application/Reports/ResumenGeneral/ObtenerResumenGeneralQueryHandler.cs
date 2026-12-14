using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Application.Reports.DTOs;
using IGym.Domain.Enums;
using IGym.Domain.ObjectValue;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace IGym.Application.Reports.ResumenGeneral;

/// <summary>
/// Resumen general del gimnasio. Se cachea por unos segundos porque el panel lo
/// refresca ante cada ingreso en tiempo real.
/// </summary>
public sealed class ObtenerResumenGeneralQueryHandler
    : IRequestHandler<ObtenerResumenGeneralQuery, Resultado<ResumenGeneralDto>>
{
    private const int SegundosDeCache = 3;

    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;
    private readonly IMemoryCache _cache;

    public ObtenerResumenGeneralQueryHandler(
        IApplicationDbContext db,
        IProveedorFechaHora fechaHora,
        IMemoryCache cache)
    {
        _db = db;
        _fechaHora = fechaHora;
        _cache = cache;
    }

    public async Task<Resultado<ResumenGeneralDto>> Handle(
        ObtenerResumenGeneralQuery request,
        CancellationToken cancellationToken)
    {
        var hoy = _fechaHora.Hoy;
        var (inicioDiaUtc, finDiaUtc) = _fechaHora.RangoUtcDelDia(hoy);
        var (inicioMesUtc, finMesUtc) = _fechaHora.RangoUtcDelMes(hoy);

        var claveCache = $"resumen-general:{hoy:yyyy-MM-dd}";

        if (_cache.TryGetValue(claveCache, out ResumenGeneralDto? cacheado) && cacheado is not null)
        {
            return Resultado<ResumenGeneralDto>.Ok(cacheado);
        }

        // Socios: total y activos en una sola consulta.
        var sociosPorEstado = await _db.Socios
            .GroupBy(s => s.Activo)
            .Select(g => new { Activo = g.Key, Cantidad = g.Count() })
            .ToListAsync(cancellationToken);

        var sociosTotal = sociosPorEstado.Sum(x => x.Cantidad);
        var sociosActivos = sociosPorEstado.FirstOrDefault(x => x.Activo)?.Cantidad ?? 0;

        var sociosSinMembresia = await _db.Socios.CountAsync(
            s => s.Activo && !s.Membresias.Any(m =>
                m.Estado != EstadoMembresia.Cancelada &&
                m.Vigencia.Inicio <= hoy &&
                m.Vigencia.Fin >= hoy),
            cancellationToken);

        // Membresías: activas y vencidas en una sola consulta.
        var membresiasStats = await _db.Membresias
            .Where(m => m.Estado != EstadoMembresia.Cancelada)
            .GroupBy(m => m.Vigencia.Fin < hoy ? "vencida" : (m.Vigencia.Inicio <= hoy ? "activa" : "futura"))
            .Select(g => new { Grupo = g.Key, Cantidad = g.Count() })
            .ToListAsync(cancellationToken);

        var membresiasActivas = membresiasStats.FirstOrDefault(x => x.Grupo == "activa")?.Cantidad ?? 0;
        var membresiasVencidas = membresiasStats.FirstOrDefault(x => x.Grupo == "vencida")?.Cantidad ?? 0;

        // Ingresos del día: autorizados y rechazados en una sola consulta.
        var ingresosStats = await _db.Ingresos
            .Where(i => i.FechaHora >= inicioDiaUtc && i.FechaHora < finDiaUtc)
            .GroupBy(i => i.Autorizado)
            .Select(g => new { Autorizado = g.Key, Cantidad = g.Count() })
            .ToListAsync(cancellationToken);

        var ingresosHoy = ingresosStats.FirstOrDefault(x => x.Autorizado)?.Cantidad ?? 0;
        var ingresosRechazadosHoy = ingresosStats.FirstOrDefault(x => !x.Autorizado)?.Cantidad ?? 0;

        // Recaudación del mes en la base de datos, sin traer los montos a memoria.
        var recaudacionMes = await _db.Pagos
            .Where(p => !p.Anulado && p.FechaPago >= inicioMesUtc && p.FechaPago < finMesUtc)
            .SumAsync(p => (decimal?)p.Monto.Monto, cancellationToken) ?? 0m;

        var pagosMes = await _db.Pagos
            .CountAsync(p => !p.Anulado && p.FechaPago >= inicioMesUtc && p.FechaPago < finMesUtc, cancellationToken);

        var dto = new ResumenGeneralDto(
            sociosTotal,
            sociosActivos,
            sociosSinMembresia,
            membresiasActivas,
            membresiasVencidas,
            ingresosHoy,
            ingresosRechazadosHoy,
            recaudacionMes,
            pagosMes,
            Dinero.MonedaPorDefecto);

        _cache.Set(claveCache, dto, TimeSpan.FromSeconds(SegundosDeCache));

        return Resultado<ResumenGeneralDto>.Ok(dto);
    }
}
