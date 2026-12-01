using IGym.Application.Common.Interfaces;
using IGym.Application.Common.Mapeos;
using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using IGym.Domain.Entities;
using IGym.Domain.ObjectValue;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace IGym.Application.Members.CrearSocio;

public sealed class CrearSocioCommandHandler : IRequestHandler<CrearSocioCommand, Resultado<SocioDto>>
{
    private readonly IApplicationDbContext _db;
    private readonly IProveedorFechaHora _fechaHora;

    public CrearSocioCommandHandler(IApplicationDbContext db, IProveedorFechaHora fechaHora)
    {
        _db = db;
        _fechaHora = fechaHora;
    }

    public async Task<Resultado<SocioDto>> Handle(CrearSocioCommand request, CancellationToken cancellationToken)
    {
        var documento = Socio.NormalizarDocumento(request.Documento);

        var existe = await _db.Socios.AnyAsync(s => s.Documento == documento, cancellationToken);
        if (existe)
        {
            return Resultado<SocioDto>.Falla($"Ya existe un socio con el DNI {documento}.", 409);
        }

        var email = string.IsNullOrWhiteSpace(request.Email) ? null : Email.Crear(request.Email);

        var socio = Socio.Crear(
            documento,
            request.Nombre,
            request.Apellido,
            request.Telefono,
            _fechaHora.Hoy,
            email);

        socio.MarcarComoProfesor(request.EsProfesor);

        _db.Socios.Add(socio);

        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // Protege ante dos altas simultáneas con el mismo DNI (índice único).
            return Resultado<SocioDto>.Falla($"Ya existe un socio con el DNI {documento}.", 409);
        }

        return Resultado<SocioDto>.Ok(socio.MapearDto(_fechaHora.Hoy));
    }
}
