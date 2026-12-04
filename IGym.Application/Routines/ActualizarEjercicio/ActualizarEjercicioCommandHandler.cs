using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Routines.Common;
using IGym.Application.Routines.DTOs;
using IGym.Domain.Entities;
using IGym.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Routines.ActualizarEjercicio;

public sealed class ActualizarEjercicioCommandHandler
    : IRequestHandler<ActualizarEjercicioCommand, Resultado<RutinaEjercicioDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;

    public ActualizarEjercicioCommandHandler(IApplicationDbContext db, ICurrentUserService usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado<RutinaEjercicioDto>> Handle(
        ActualizarEjercicioCommand request,
        CancellationToken cancellationToken)
    {
        var socioId = await _db.ObtenerSocioIdAsync(_usuarioActual, cancellationToken);
        if (socioId is null)
        {
            return Resultado<RutinaEjercicioDto>.Falla("No hay un socio autenticado.", 401);
        }

        var rutina = await _db.ObtenerRutinaAsync(request.RutinaId, socioId.Value, cancellationToken);
        if (rutina is null)
        {
            return Resultado<RutinaEjercicioDto>.Falla("La rutina no existe.", 404);
        }

        var ejercicio = rutina.Ejercicios.FirstOrDefault(e => e.Id == request.RutinaEjercicioId);
        if (ejercicio is null)
        {
            return Resultado<RutinaEjercicioDto>.Falla("El ejercicio no está en la rutina.", 404);
        }

        var cambio = ejercicio.Peso != request.Peso || ejercicio.Repeticiones != request.Repeticiones;

        try
        {
            ejercicio.ActualizarCarga(request.Peso, request.Repeticiones);
        }
        catch (DomainException ex)
        {
            return Resultado<RutinaEjercicioDto>.Falla(ex.Message, 400);
        }

        if (cambio && (request.Peso > 0 || request.Repeticiones > 0))
        {
            _db.RegistrosCarga.Add(
                RegistroCarga.Crear(socioId.Value, rutina, ejercicio, request.Peso, request.Repeticiones));
        }

        await _db.SaveChangesAsync(cancellationToken);

        return Resultado<RutinaEjercicioDto>.Ok(ejercicio.MapearDto());
    }
}
