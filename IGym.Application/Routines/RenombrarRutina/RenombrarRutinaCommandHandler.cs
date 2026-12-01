using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Routines.Common;
using IGym.Application.Routines.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Routines.RenombrarRutina;

public sealed class RenombrarRutinaCommandHandler
    : IRequestHandler<RenombrarRutinaCommand, Resultado<RutinaDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;

    public RenombrarRutinaCommandHandler(IApplicationDbContext db, ICurrentUserService usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado<RutinaDto>> Handle(RenombrarRutinaCommand request, CancellationToken cancellationToken)
    {
        var socioId = await _db.ObtenerSocioIdAsync(_usuarioActual, cancellationToken);
        if (socioId is null)
        {
            return Resultado<RutinaDto>.Falla("No hay un socio autenticado.", 401);
        }

        var rutina = await _db.ObtenerRutinaAsync(request.RutinaId, socioId.Value, cancellationToken);
        if (rutina is null)
        {
            return Resultado<RutinaDto>.Falla("La rutina no existe.", 404);
        }

        var nombre = request.Nombre.Trim();
        var existe = await _db.Rutinas.AnyAsync(
            r => r.SocioId == socioId && r.Nombre == nombre && r.Id != rutina.Id,
            cancellationToken);

        if (existe)
        {
            return Resultado<RutinaDto>.Falla("Ya tenés otra rutina con ese nombre.", 409);
        }

        rutina.Renombrar(nombre);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Resultado<RutinaDto>.Falla("Ya tenés otra rutina con ese nombre.", 409);
        }

        return Resultado<RutinaDto>.Ok(rutina.MapearDto());
    }
}
