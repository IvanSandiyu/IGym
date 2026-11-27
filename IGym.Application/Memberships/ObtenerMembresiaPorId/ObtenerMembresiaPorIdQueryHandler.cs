using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Memberships.ObtenerMembresiaPorId;

public sealed class ObtenerMembresiaPorIdQueryHandler
    : IRequestHandler<ObtenerMembresiaPorIdQuery, Resultado<MembresiaDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ObtenerMembresiaPorIdQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<MembresiaDto>> Handle(
        ObtenerMembresiaPorIdQuery request,
        CancellationToken cancellationToken)
    {
        var membresia = await _db.Membresias
            .AsNoTracking()
            .Include(m => m.Socio)
            .Include(m => m.Plan)
            .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);

        if (membresia is null)
        {
            return Resultado<MembresiaDto>.Falla("La membresía no existe.", 404);
        }

        return Resultado<MembresiaDto>.Ok(membresia.MapearDto(_fechaHora.Hoy));
    }
}
