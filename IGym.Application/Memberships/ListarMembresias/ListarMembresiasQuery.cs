using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using IGym.Domain.Enums;
using MediatR;

namespace IGym.Application.Memberships.ListarMembresias;

public sealed record ListarMembresiasQuery(
    int? SocioId = null,
    EstadoMembresia? Estado = null,
    bool? Vigentes = null,
    int Pagina = 1,
    int TamanoPagina = 20) : IRequest<Resultado<Paginado<MembresiaDto>>>;
