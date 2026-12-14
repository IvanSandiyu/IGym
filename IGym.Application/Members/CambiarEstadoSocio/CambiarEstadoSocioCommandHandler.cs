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

        // El acceso al portal usa un Usuario vinculado al socio. Sincronizamos su
        // estado para que la baja también bloquee el login, además de la
        // revalidación del JWT que hace la API en cada petición.
        var usuario = await _db.Usuarios
            .FirstOrDefaultAsync(u => u.SocioId == socio.Id, cancellationToken);

        usuario?.CambiarEstado(request.Activo);

        await _db.SaveChangesAsync(cancellationToken);

        return Resultado.Ok();
    }
}
