using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Payments.DTOs;
using IGym.Domain.Entities;
using IGym.Domain.Enums;
using IGym.Domain.ObjectValue;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Payments.RegistrarPago;

public sealed class RegistrarPagoCommandHandler : IRequestHandler<RegistrarPagoCommand, Resultado<PagoDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;
    private readonly ICurrentUserService _usuarioActual;

    public RegistrarPagoCommandHandler(
        IApplicationDbContext db,
        IProveedorFechaHora fechaHora,
        ICurrentUserService usuarioActual)
    {
        _db = db;
        _fechaHora = fechaHora;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado<PagoDto>> Handle(RegistrarPagoCommand request, CancellationToken cancellationToken)
    {
        var socio = await _db.Socios
            .Include(s => s.Membresias)
            .FirstOrDefaultAsync(s => s.Id == request.SocioId, cancellationToken);

        if (socio is null)
        {
            return Resultado<PagoDto>.Falla("El socio no existe.", 404);
        }

        if (!socio.Activo)
        {
            return Resultado<PagoDto>.Falla("El socio está inactivo. Actívelo antes de registrar un pago.", 409);
        }

        var plan = request.PlanId is { } planId
            ? await _db.Planes.FirstOrDefaultAsync(p => p.Id == planId, cancellationToken)
            : await _db.Planes
                .Where(p => p.Activo)
                .OrderBy(p => p.Id)
                .FirstOrDefaultAsync(cancellationToken);

        if (plan is null)
        {
            return Resultado<PagoDto>.Falla("El plan de membresía no existe.", 404);
        }

        if (!plan.Activo)
        {
            return Resultado<PagoDto>.Falla("El plan de membresía está inactivo.", 409);
        }

        var hoy = _fechaHora.Hoy;

        var ultimaMembresia = socio.Membresias
            .Where(m => m.Estado != EstadoMembresia.Cancelada)
            .OrderByDescending(m => m.Vigencia.Fin)
            .FirstOrDefault();

        // Si el socio todavía tiene una membresía vigente, la nueva comienza al día siguiente.
        var inicio = ultimaMembresia is not null && ultimaMembresia.Vigencia.Fin >= hoy
            ? ultimaMembresia.Vigencia.Fin.AddDays(1)
            : hoy;

        var vigencia = RangoFechas.DesdeDias(inicio, plan.DuracionDias);
        var membresia = Membresia.Crear(socio, plan, vigencia, Dinero.Crear(plan.Precio.Monto, plan.Precio.Moneda));

        var pago = Pago.Crear(
            socio,
            membresia,
            Dinero.Crear(plan.Precio.Monto, plan.Precio.Moneda),
            request.MedioPago,
            _fechaHora.AhoraUtc,
            request.Observaciones,
            _usuarioActual.UsuarioId);

        _db.Pagos.Add(pago);
        await _db.SaveChangesAsync(cancellationToken);

        return Resultado<PagoDto>.Ok(pago.MapearDto(hoy));
    }
}
