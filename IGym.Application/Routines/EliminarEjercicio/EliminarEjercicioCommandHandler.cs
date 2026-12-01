using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Application.Routines.Common;
using MediatR;

namespace IGym.Application.Routines.EliminarEjercicio;

public sealed class EliminarEjercicioCommandHandler
    : IRequestHandler<EliminarEjercicioCommand, Resultado>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;

    public EliminarEjercicioCommandHandler(IApplicationDbContext db, ICurrentUserService usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado> Handle(EliminarEjercicioCommand request, CancellationToken cancellationToken)
    {
        var socioId = await _db.ObtenerSocioIdAsync(_usuarioActual, cancellationToken);
        if (socioId is null)
        {
            return Resultado.Falla("No hay un socio autenticado.", 401);
        }

        var rutina = await _db.ObtenerRutinaAsync(request.RutinaId, socioId.Value, cancellationToken);
        if (rutina is null)
        {
            return Resultado.Falla("La rutina no existe.", 404);
        }

        var ejercicio = rutina.Ejercicios.FirstOrDefault(e => e.Id == request.RutinaEjercicioId);
        if (ejercicio is null)
        {
            return Resultado.Falla("El ejercicio no está en la rutina.", 404);
        }

        rutina.QuitarEjercicio(ejercicio);
        await _db.SaveChangesAsync(cancellationToken);

        return Resultado.Ok();
    }
}
