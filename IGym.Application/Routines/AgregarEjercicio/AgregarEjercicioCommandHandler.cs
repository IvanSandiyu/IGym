using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Routines.Common;
using IGym.Application.Routines.DTOs;
using IGym.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Routines.AgregarEjercicio;

public sealed class AgregarEjercicioCommandHandler
    : IRequestHandler<AgregarEjercicioCommand, Resultado<RutinaDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;

    public AgregarEjercicioCommandHandler(IApplicationDbContext db, ICurrentUserService usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado<RutinaDto>> Handle(AgregarEjercicioCommand request, CancellationToken cancellationToken)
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

        try
        {
            rutina.AgregarEjercicio(
                request.EjercicioId,
                request.Nombre,
                request.Grupo,
                request.Musculo,
                request.Equipo,
                request.GifUrl,
                request.Peso,
                request.Repeticiones);
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return Resultado<RutinaDto>.Falla(ex.Message, 409);
        }

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            return Resultado<RutinaDto>.Falla("El ejercicio ya está en la rutina.", 409);
        }

        return Resultado<RutinaDto>.Ok(rutina.MapearDto());
    }
}
