using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Members.CambiarEstadoSocio;

public sealed class CambiarEstadoSocioCommandHandler : IRequestHandler<CambiarEstadoSocioCommand, Resultado>
{
    private readonly IApplicationDbContext _db;

    public CambiarEstadoSocioCommandHandler(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<Resultado> Handle(CambiarEstadoSocioCommand request, CancellationToken cancellationToken)
    {
        var socio = await _db.Socios.FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (socio is null)
        {
            return Resultado.Falla("El socio no existe.", 404);
        }

        socio.CambiarEstado(request.Activo);
        await _db.SaveChangesAsync(cancellationToken);

        return Resultado.Ok();
    }
}
