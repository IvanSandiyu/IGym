using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Application.Reports.DTOs;
using IGym.Domain.ObjectValue;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Reports.Recaudacion;

public sealed class ObtenerRecaudacionQueryHandler
    : IRequestHandler<ObtenerRecaudacionQuery, Resultado<RecaudacionDto>>
{
    private const int MaximoDias = 366;

    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ObtenerRecaudacionQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<RecaudacionDto>> Handle(
        ObtenerRecaudacionQuery request,
        CancellationToken cancellationToken)
    {
        if (request.Desde > request.Hasta)
        {
            return Resultado<RecaudacionDto>.Falla("La fecha desde no puede ser posterior a la fecha hasta.", 400);
        }

        if (request.Hasta.DayNumber - request.Desde.DayNumber + 1 > MaximoDias)
        {
            return Resultado<RecaudacionDto>.Falla($"El rango no puede superar los {MaximoDias} días.", 400);
        }

        var (inicioUtc, _) = _fechaHora.RangoUtcDelDia(request.Desde);
        var (_, finUtc) = _fechaHora.RangoUtcDelDia(request.Hasta);

        var pagos = await _db.Pagos
            .AsNoTracking()
            .Where(p => !p.Anulado && p.FechaPago >= inicioUtc && p.FechaPago < finUtc)
            .Select(p => new
            {
                p.Monto.Monto,
                p.Monto.Moneda,
                p.MedioPago,
                p.FechaPago
            })
            .ToListAsync(cancellationToken);

        var moneda = pagos.FirstOrDefault()?.Moneda ?? Dinero.MonedaPorDefecto;

        var porDia = pagos
            .GroupBy(p => DateOnly.FromDateTime(_fechaHora.ConvertirALocal(p.FechaPago)))
            .ToDictionary(
                g => g.Key,
                g => new RecaudacionPorDiaDto(g.Key, g.Count(), g.Sum(x => x.Monto)));

        var dias = new List<RecaudacionPorDiaDto>();
        for (var fecha = request.Desde; fecha <= request.Hasta; fecha = fecha.AddDays(1))
        {
            dias.Add(porDia.TryGetValue(fecha, out var dia)
                ? dia
                : new RecaudacionPorDiaDto(fecha, 0, 0));
        }

        var porMedio = pagos
            .GroupBy(p => p.MedioPago.ToString())
            .Select(g => new RecaudacionPorMedioDto(g.Key, g.Count(), g.Sum(x => x.Monto)))
            .OrderByDescending(x => x.Total)
            .ToList();

        var resultado = new RecaudacionDto(
            request.Desde,
            request.Hasta,
            pagos.Sum(p => p.Monto),
            pagos.Count,
            moneda,
            dias,
            porMedio);

        return Resultado<RecaudacionDto>.Ok(resultado);
    }
}
