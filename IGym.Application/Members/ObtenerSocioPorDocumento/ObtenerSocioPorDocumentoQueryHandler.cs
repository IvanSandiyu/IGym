using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using IGym.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Members.ObtenerSocioPorDocumento;

public sealed class ObtenerSocioPorDocumentoQueryHandler
    : IRequestHandler<ObtenerSocioPorDocumentoQuery, Resultado<SocioDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ObtenerSocioPorDocumentoQueryHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<SocioDto>> Handle(
        ObtenerSocioPorDocumentoQuery request,
        CancellationToken cancellationToken)
    {
        var documento = Socio.NormalizarDocumento(request.Documento);

        var socio = await _db.Socios
            .AsNoTracking()
            .Include(s => s.Membresias)
                .ThenInclude(m => m.Plan)
            .FirstOrDefaultAsync(s => s.Documento == documento, cancellationToken);

        if (socio is null)
        {
            return Resultado<SocioDto>.Falla("El socio no existe.", 404);
        }

        return Resultado<SocioDto>.Ok(socio.MapearDto(_fechaHora.Hoy));
    }
}
