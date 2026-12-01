using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Portal.DTOs;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Portal.ObtenerPerfilSocio;

public sealed class ObtenerPerfilSocioQueryHandler
    : IRequestHandler<ObtenerPerfilSocioQuery, Resultado<SocioPortalDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _usuarioActual;
    private readonly IProveedorFechaHora _fechaHora;

    public ObtenerPerfilSocioQueryHandler(
        IApplicationDbContext db,
        ICurrentUserService usuarioActual,
        IProveedorFechaHora fechaHora)
    {
        _db = db;
        _usuarioActual = usuarioActual;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<SocioPortalDto>> Handle(
        ObtenerPerfilSocioQuery request,
        CancellationToken cancellationToken)
    {
        if (_usuarioActual.UsuarioId is not { } usuarioId)
        {
            return Resultado<SocioPortalDto>.Falla("No hay un socio autenticado.", 401);
        }

        var usuario = await _db.Usuarios
            .AsNoTracking()
            .Include(u => u.Socio)
            .ThenInclude(s => s!.Membresias)
            .ThenInclude(m => m.Plan)
            .FirstOrDefaultAsync(
                u => u.Id == usuarioId && u.Rol == RolUsuario.Socio,
                cancellationToken);

        if (usuario?.Socio is null)
        {
            return Resultado<SocioPortalDto>.Falla("El socio no existe o está inactivo.", 401);
        }

        var socio = usuario.Socio;
        var hoy = _fechaHora.Hoy;

        var vigente = socio.MembresiaActual(hoy);

        var ultima = socio.Membresias
            .Where(m => m.Estado != EstadoMembresia.Cancelada)
            .OrderByDescending(m => m.Vigencia.Fin)
            .FirstOrDefault();

        // Si no hay una membresía vigente, mostramos la última vencida para que
        // el socio vea hasta cuándo estuvo habilitado.
        var actual = vigente ?? (ultima is not null && ultima.Vigencia.Fin < hoy ? ultima : null);

        var programada = socio.Membresias
            .Where(m => m.Estado != EstadoMembresia.Cancelada && m.Vigencia.Inicio > hoy)
            .OrderBy(m => m.Vigencia.Inicio)
            .FirstOrDefault();

        var dto = new SocioPortalDto(
            socio.Id,
            socio.Documento,
            socio.Nombre,
            socio.Apellido,
            socio.NombreCompleto,
            socio.Telefono,
            socio.FechaAlta,
            socio.Activo,
            actual?.MapearResumen(hoy),
            programada?.MapearResumen(hoy),
            usuario.DebeCambiarPassword);

        return Resultado<SocioPortalDto>.Ok(dto);
    }
}
