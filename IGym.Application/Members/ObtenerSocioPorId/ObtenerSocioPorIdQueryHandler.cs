using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Members.ObtenerSocioPorId;

public sealed class ObtenerSocioPorIdQueryHandler : IRequestHandler<ObtenerSocioPorIdQuery, Resultado<SocioDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ObtenerSocioPorIdQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<SocioDto>> Handle(ObtenerSocioPorIdQuery request, CancellationToken cancellationToken)
    {
        var socio = await _db.Socios
            .AsNoTracking()
            .Include(s => s.Membresias)
                .ThenInclude(m => m.Plan)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (socio is null)
        {
            return Resultado<SocioDto>.Falla("El socio no existe.", 404);
        }

        return Resultado<SocioDto>.Ok(socio.MapearDto(_fechaHora.Hoy));
    }
}
