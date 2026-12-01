using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Routines.Common;
using IGym.Application.Routines.DTOs;
using IGym.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Routines.CrearRutina;

public sealed class CrearRutinaCommandHandler : IRequestHandler<CrearRutinaCommand, Resultado<RutinaDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;

    public CrearRutinaCommandHandler(IApplicationDbContext db, ICurrentUserService usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado<RutinaDto>> Handle(CrearRutinaCommand request, CancellationToken cancellationToken)
    {
        var socioId = await _db.ObtenerSocioIdAsync(_usuarioActual, cancellationToken);
        if (socioId is null)
        {
            return Resultado<RutinaDto>.Falla("No hay un socio autenticado.", 401);
        }

        var socio = await _db.Socios.FirstOrDefaultAsync(s => s.Id == socioId, cancellationToken);
        if (socio is null)
        {
            return Resultado<RutinaDto>.Falla("El socio no existe.", 404);
        }

        var nombre = request.Nombre.Trim();
        var existe = await _db.Rutinas.AnyAsync(
            r => r.SocioId == socioId && r.Nombre == nombre,
            cancellationToken);

        if (existe)
        {
            return Resultado<RutinaDto>.Falla("Ya tenés una rutina con ese nombre.", 409);
        }

        var rutina = Rutina.Crear(socio, nombre);
        _db.Rutinas.Add(rutina);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Resultado<RutinaDto>.Falla("Ya tenés una rutina con ese nombre.", 409);
        }

        return Resultado<RutinaDto>.Ok(rutina.MapearDto());
    }
}
