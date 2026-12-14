using System.Data;
using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Payments.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Payments.AnularPago;

/// <summary>
/// Anula un pago registrado por error. El pago queda en el historial pero deja
/// de computarse en la recaudación y su membresía asociada se cancela.
/// </summary>
public sealed class AnularPagoCommandHandler : IRequestHandler<AnularPagoCommand, Resultado<PagoDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public AnularPagoCommandHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<PagoDto>> Handle(
        AnularPagoCommand request,
        CancellationToken cancellationToken)
    {
        var estrategia = _db.Database.CreateExecutionStrategy();

        return await estrategia.ExecuteAsync(async () =>
        {
            _db.ChangeTracker.Clear();

            await using var transaccion = await _db.Database.BeginTransactionAsync(
                IsolationLevel.ReadCommitted,
                cancellationToken);

            try
            {
                var pago = await _db.Pagos
                    .Include(p => p.Socio)
                    .Include(p => p.Membresia)
                        .ThenInclude(m => m.Plan)
                    .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

                if (pago is null)
                {
                    return Resultado<PagoDto>.Falla("El pago no existe.", 404);
                }

                if (pago.Anulado)
                {
                    return Resultado<PagoDto>.Falla("El pago ya está anulado.", 409);
                }

                pago.Anular(_fechaHora.AhoraUtc, request.Motivo);

                if (pago.Membresia is not null)
                {
                    pago.Membresia.Cancelar();
                }

                await _db.SaveChangesAsync(cancellationToken);
                await transaccion.CommitAsync(cancellationToken);

                return Resultado<PagoDto>.Ok(pago.MapearDto(_fechaHora.Hoy));
            }
            catch (DbUpdateConcurrencyException)
            {
                await transaccion.RollbackAsync(cancellationToken);
                return Resultado<PagoDto>.Falla(
                    "El pago no pudo anularse por una operación concurrente. Intente nuevamente.",
                    409);
            }
        });
    }
}
