using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using IGym.Application.Routines.Common;
using MediatR;

namespace IGym.Application.Routines.EliminarRutina;

public sealed class EliminarRutinaCommandHandler
    : IRequestHandler<EliminarRutinaCommand, Resultado>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;

    public EliminarRutinaCommandHandler(IApplicationDbContext db, ICurrentUserService usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado> Handle(EliminarRutinaCommand request, CancellationToken cancellationToken)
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

        _db.Rutinas.Remove(rutina);
        await _db.SaveChangesAsync(cancellationToken);

        return Resultado.Ok();
    }
}
