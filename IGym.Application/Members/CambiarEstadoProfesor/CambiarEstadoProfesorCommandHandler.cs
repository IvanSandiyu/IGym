using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Members.CambiarEstadoProfesor;

public sealed class CambiarEstadoProfesorCommandHandler
    : IRequestHandler<CambiarEstadoProfesorCommand, Resultado<SocioDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public CambiarEstadoProfesorCommandHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<SocioDto>> Handle(
        CambiarEstadoProfesorCommand request,
        CancellationToken cancellationToken)
    {
        var socio = await _db.Socios
            .Include(s => s.Membresias)
            .FirstOrDefaultAsync(s => s.Id == request.SocioId, cancellationToken);

        if (socio is null)
        {
            return Resultado<SocioDto>.Falla("El socio no existe.", 404);
        }

        socio.MarcarComoProfesor(request.EsProfesor);
        await _db.SaveChangesAsync(cancellationToken);

        return Resultado<SocioDto>.Ok(socio.MapearDto(_fechaHora.Hoy));
    }
}
