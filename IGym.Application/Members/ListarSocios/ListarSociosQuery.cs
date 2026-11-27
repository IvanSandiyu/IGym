using IGym.Application.Common.Models;
using IGym.Application.Members.DTOs;
using MediatR;

namespace IGym.Application.Members.ListarSocios;

public sealed record ListarSociosQuery(
    string? Buscar = null,
    bool? SoloActivos = null,
    int Pagina = 1,
    int TamanoPagina = 20) : IRequest<Resultado<Paginado<SocioDto>>>;
