using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using IGym.Domain.ObjectValue;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Members.ActualizarSocio;

public sealed class ActualizarSocioCommandHandler : IRequestHandler<ActualizarSocioCommand, Resultado<SocioDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public ActualizarSocioCommandHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<SocioDto>> Handle(ActualizarSocioCommand request, CancellationToken cancellationToken)
    {
        var socio = await _db.Socios
            .Include(s => s.Membresias)
                .ThenInclude(m => m.Plan)
            .FirstOrDefaultAsync(s => s.Id == request.Id, cancellationToken);

        if (socio is null)
        {
            return Resultado<SocioDto>.Falla("El socio no existe.", 404);
        }

        var email = string.IsNullOrWhiteSpace(request.Email) ? null : Email.Crear(request.Email);

        socio.ActualizarDatos(request.Nombre, request.Apellido, request.Telefono, email);

        if (request.EsProfesor is { } esProfesor)
        {
            socio.MarcarComoProfesor(esProfesor);
        }

        await _db.SaveChangesAsync(cancellationToken);

        return Resultado<SocioDto>.Ok(socio.MapearDto(_fechaHora.Hoy));
    }
}
