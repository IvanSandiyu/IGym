using System.Data;
using IGym.Application.Checkins.DTOs;
using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using IGym.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Checkins.RegistrarIngreso;

/// <summary>
/// Registra el ingreso de un socio a partir de su DNI. Siempre devuelve un resultado
/// (autorizado o rechazado) para que la recepción pueda mostrar el motivo.
/// </summary>
public sealed class RegistrarIngresoCommandHandler
    : IRequestHandler<RegistrarIngresoCommand, Resultado<RegistrarIngresoResultadoDto>>
{
    private const int HorasEntreIngresos = 12;

    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;
    private readonly ICurrentUserService _usuarioActual;

    public RegistrarIngresoCommandHandler(
        IApplicationDbContext db,
        IProveedorFechaHora fechaHora,
        ICurrentUserService usuarioActual)
    {
        _db = db;
        _fechaHora = fechaHora;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado<RegistrarIngresoResultadoDto>> Handle(
        RegistrarIngresoCommand request,
        CancellationToken cancellationToken)
    {
        var documento = Socio.NormalizarDocumento(request.Documento);
        var hoy = _fechaHora.Hoy;
        var ahoraUtc = _fechaHora.AhoraUtc;
        var usuarioId = _usuarioActual.UsuarioId;

        var estrategia = _db.Database.CreateExecutionStrategy();

        return await estrategia.ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();

            await using var transaccion = await _db.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

            var socio = await _db.Socios
                .Include(s => s.Membresias)
                    .ThenInclude(m => m.Plan)
                .FirstOrDefaultAsync(s => s.Documento == documento, cancellationToken);

            if (socio is null)
            {
                var rechazo = Ingreso.CrearRechazado(
                    null,
                    documento,
                    MotivoRechazoIngreso.SocioNoEncontrado,
                    ahoraUtc,
                    usuarioId);

                _db.Ingresos.Add(rechazo);
                await _db.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                return Resultado<RegistrarIngresoResultadoDto>.Ok(new RegistrarIngresoResultadoDto(
                    rechazo.Id,
                    false,
                    "No existe un socio con ese DNI.",
                    null,
                    null,
                    null,
                    null));
            }

            if (!socio.Activo)
            {
                var rechazo = Ingreso.CrearRechazado(
                    socio,
                    documento,
                    MotivoRechazoIngreso.SocioInactivo,
                    ahoraUtc,
                    usuarioId);

                _db.Ingresos.Add(rechazo);
                await _db.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                return Resultado<RegistrarIngresoResultadoDto>.Ok(new RegistrarIngresoResultadoDto(
                    rechazo.Id,
                    false,
                    "El socio está inactivo.",
                    socio.MapearDto(hoy),
                    null,
                    null,
                    null));
            }

            // Los profesores ingresan libremente, sin membresía ni restricción de 12 horas.
            if (socio.EsProfesor)
            {
                var ingresoProfesor = Ingreso.CrearAutorizado(socio, null, ahoraUtc, usuarioId);
                _db.Ingresos.Add(ingresoProfesor);
                await _db.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                return Resultado<RegistrarIngresoResultadoDto>.Ok(new RegistrarIngresoResultadoDto(
                    ingresoProfesor.Id,
                    true,
                    "Ingreso autorizado (profesor).",
                    socio.MapearDto(hoy),
                    null,
                    null,
                    null));
            }

            var ultimoIngreso = await _db.Ingresos
                .Where(i => i.SocioId == socio.Id && i.Autorizado)
                .OrderByDescending(i => i.FechaHora)
                .Select(i => (DateTime?)i.FechaHora)
                .FirstOrDefaultAsync(cancellationToken);

            var proximoIngreso = ultimoIngreso?.AddHours(HorasEntreIngresos);

            if (proximoIngreso is not null && proximoIngreso > ahoraUtc)
            {
                var rechazo = Ingreso.CrearRechazado(
                    socio,
                    documento,
                    MotivoRechazoIngreso.IngresoReciente,
                    ahoraUtc,
                    usuarioId);

                _db.Ingresos.Add(rechazo);
                await _db.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                var proximoLocal = _fechaHora.ConvertirALocal(proximoIngreso.Value);
                var mensaje = $"Ya registró un ingreso en las últimas {HorasEntreIngresos} horas. " +
                              $"Podrá volver a ingresar el {proximoLocal:dd/MM/yyyy} a las {proximoLocal:HH:mm}.";

                return Resultado<RegistrarIngresoResultadoDto>.Ok(new RegistrarIngresoResultadoDto(
                    rechazo.Id,
                    false,
                    mensaje,
                    socio.MapearDto(hoy),
                    null,
                    ultimoIngreso,
                    proximoIngreso));
            }

            try
            {
                var membresiaVigente = socio.ObtenerMembresiaVigente(hoy);

                var ingreso = Ingreso.CrearAutorizado(socio, membresiaVigente, ahoraUtc, usuarioId);
                _db.Ingresos.Add(ingreso);
                await _db.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                return Resultado<RegistrarIngresoResultadoDto>.Ok(new RegistrarIngresoResultadoDto(
                    ingreso.Id,
                    true,
                    "Ingreso autorizado.",
                    socio.MapearDto(hoy),
                    membresiaVigente.MapearResumen(hoy),
                    ultimoIngreso,
                    ahoraUtc.AddHours(HorasEntreIngresos)));
            }
            catch (MembresiaVencidaException)
            {
                var motivo = socio.Membresias.Any()
                    ? MotivoRechazoIngreso.MembresiaVencida
                    : MotivoRechazoIngreso.SinMembresia;

                var mensaje = motivo == MotivoRechazoIngreso.MembresiaVencida
                    ? "La membresía del socio está vencida."
                    : "El socio no tiene ninguna membresía registrada.";

                var rechazo = Ingreso.CrearRechazado(socio, documento, motivo, ahoraUtc, usuarioId);
                _db.Ingresos.Add(rechazo);
                await _db.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                return Resultado<RegistrarIngresoResultadoDto>.Ok(new RegistrarIngresoResultadoDto(
                    rechazo.Id,
                    false,
                    mensaje,
                    socio.MapearDto(hoy),
                    null,
                    ultimoIngreso,
                    proximoIngreso));
            }
        });
    }
}
