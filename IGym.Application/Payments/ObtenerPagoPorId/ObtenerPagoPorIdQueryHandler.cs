using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Payments.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Payments.ObtenerPagoPorId;

public sealed class ObtenerPagoPorIdQueryHandler
    : IRequestHandler<ObtenerPagoPorIdQuery, Resultado<PagoDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ObtenerPagoPorIdQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<PagoDto>> Handle(
        ObtenerPagoPorIdQuery request,
        CancellationToken cancellationToken)
    {
        var pago = await _db.Pagos
            .AsNoTracking()
            .Include(p => p.Socio)
            .Include(p => p.Membresia)
                .ThenInclude(m => m.Plan)
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (pago is null)
        {
            return Resultado<PagoDto>.Falla("El pago no existe.", 404);
        }

        return Resultado<PagoDto>.Ok(pago.MapearDto(_fechaHora.Hoy));
    }
}
