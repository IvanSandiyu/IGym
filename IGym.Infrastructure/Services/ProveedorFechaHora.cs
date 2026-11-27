using IGym.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;

namespace IGym.Infrastructure.Services;

/// <summary>
/// Reloj basado en TimeProvider y en la zona horaria configurada del gimnasio.
/// </summary>
public sealed class ProveedorFechaHora : IProveedorFechaHora
{
    private readonly TimeProvider _timeProvider;
    private readonly TimeZoneInfo _zonaHoraria;

    public ProveedorFechaHora(TimeProvider timeProvider, IConfiguration configuration)
    {
        _timeProvider = timeProvider;
        _zonaHoraria = ResolverZonaHoraria(configuration["ZonaHoraria"]);
    }

    public DateTime AhoraUtc => _timeProvider.GetUtcNow().UtcDateTime;

    public DateTime AhoraLocal => TimeZoneInfo.ConvertTimeFromUtc(
        DateTime.SpecifyKind(AhoraUtc, DateTimeKind.Utc),
        _zonaHoraria);

    public DateOnly Hoy => DateOnly.FromDateTime(AhoraLocal);

    public DateTime ConvertirALocal(DateTime fechaUtc)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(fechaUtc, DateTimeKind.Utc),
            _zonaHoraria);
    }

    public (DateTime InicioUtc, DateTime FinUtc) RangoUtcDelDia(DateOnly fecha)
    {
        var inicioUtc = ConvertirFechaLocalAUtc(fecha);
        var finUtc = ConvertirFechaLocalAUtc(fecha.AddDays(1));
        return (inicioUtc, finUtc);
    }

    public (DateTime InicioUtc, DateTime FinUtc) RangoUtcDelMes(DateOnly fecha)
    {
        var primerDia = new DateOnly(fecha.Year, fecha.Month, 1);
        var inicioUtc = ConvertirFechaLocalAUtc(primerDia);
        var finUtc = ConvertirFechaLocalAUtc(primerDia.AddMonths(1));
        return (inicioUtc, finUtc);
    }

    private DateTime ConvertirFechaLocalAUtc(DateOnly fecha)
    {
        var local = fecha.ToDateTime(TimeOnly.MinValue);
        return TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(local, DateTimeKind.Unspecified),
            _zonaHoraria);
    }

    private static TimeZoneInfo ResolverZonaHoraria(string? nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return TimeZoneInfo.Local;
        }

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(nombre);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Local;
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.Local;
        }
    }
}
