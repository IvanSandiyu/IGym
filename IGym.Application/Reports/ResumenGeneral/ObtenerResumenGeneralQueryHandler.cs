using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Application.Reports.DTOs;
using IGym.Domain.Enums;
using IGym.Domain.ObjectValue;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Reports.ResumenGeneral;

public sealed class ObtenerResumenGeneralQueryHandler
    : IRequestHandler<ObtenerResumenGeneralQuery, Resultado<ResumenGeneralDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ObtenerResumenGeneralQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<ResumenGeneralDto>> Handle(
        ObtenerResumenGeneralQuery request,
        CancellationToken cancellationToken)
    {
        var hoy = _fechaHora.Hoy;
        var (inicioDiaUtc, finDiaUtc) = _fechaHora.RangoUtcDelDia(hoy);
        var (inicioMesUtc, finMesUtc) = _fechaHora.RangoUtcDelMes(hoy);

        var sociosTotal = await _db.Socios.CountAsync(cancellationToken);
        var sociosActivos = await _db.Socios.CountAsync(s => s.Activo, cancellationToken);

        var sociosSinMembresia = await _db.Socios.CountAsync(
            s => s.Activo && !s.Membresias.Any(m =>
                m.Estado != EstadoMembresia.Cancelada &&
                m.Vigencia.Inicio <= hoy &&
                m.Vigencia.Fin >= hoy),
            cancellationToken);

        var membresiasActivas = await _db.Membresias.CountAsync(
            m => m.Estado != EstadoMembresia.Cancelada &&
                 m.Vigencia.Inicio <= hoy &&
                 m.Vigencia.Fin >= hoy,
            cancellationToken);

        var membresiasVencidas = await _db.Membresias.CountAsync(
            m => m.Estado != EstadoMembresia.Cancelada && m.Vigencia.Fin < hoy,
            cancellationToken);

        var ingresosHoy = await _db.Ingresos.CountAsync(
            i => i.Autorizado && i.FechaHora >= inicioDiaUtc && i.FechaHora < finDiaUtc,
            cancellationToken);

        var ingresosRechazadosHoy = await _db.Ingresos.CountAsync(
            i => !i.Autorizado && i.FechaHora >= inicioDiaUtc && i.FechaHora < finDiaUtc,
            cancellationToken);

        var montosMes = await _db.Pagos
            .Where(p => p.FechaPago >= inicioMesUtc && p.FechaPago < finMesUtc)
            .Select(p => p.Monto.Monto)
            .ToListAsync(cancellationToken);

        return Resultado<ResumenGeneralDto>.Ok(new ResumenGeneralDto(
            sociosTotal,
            sociosActivos,
            sociosSinMembresia,
            membresiasActivas,
            membresiasVencidas,
            ingresosHoy,
            ingresosRechazadosHoy,
            montosMes.Sum(),
            montosMes.Count,
            Dinero.MonedaPorDefecto));
    }
}
