using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Routines.Common;
using IGym.Application.Routines.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Routines.ListarRutinas;

public sealed class ListarRutinasQueryHandler
    : IRequestHandler<ListarRutinasQuery, Resultado<IReadOnlyList<RutinaDto>>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;

    public ListarRutinasQueryHandler(IApplicationDbContext db, ICurrentUserService usuarioActual)
    {
        _db = db;
        _usuarioActual = usuarioActual;
    }

    public async Task<Resultado<IReadOnlyList<RutinaDto>>> Handle(
        ListarRutinasQuery request,
        CancellationToken cancellationToken)
    {
        var socioId = await _db.ObtenerSocioIdAsync(_usuarioActual, cancellationToken);
        if (socioId is null)
        {
            return Resultado<IReadOnlyList<RutinaDto>>.Falla("No hay un socio autenticado.", 401);
        }

        var rutinas = await _db.Rutinas
            .AsNoTracking()
            .Include(r => r.Ejercicios)
            .Where(r => r.SocioId == socioId)
            .OrderBy(r => r.FechaCreacion)
            .ToListAsync(cancellationToken);

        return Resultado<IReadOnlyList<RutinaDto>>.Ok(
            rutinas.Select(r => r.MapearDto()).ToList());
    }
}
