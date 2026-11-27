using IGym.Application.Common.Models;
using IGym.Application.Memberships.DTOs;
using IGym.Application.Memberships.ListarMembresias;
using IGym.Application.Memberships.ObtenerMembresiaPorId;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

[Route("api/membresias")]
public sealed class MembresiasController : ApiControllerBase
{
    private readonly ISender _sender;

    public MembresiasController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Paginado<MembresiaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] int? socioId,
        [FromQuery] EstadoMembresia? estado,
        [FromQuery] bool? vigentes,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListarMembresiasQuery(socioId, estado, vigentes, pagina, tamanoPagina);
        return Responder(await _sender.Send(query, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MembresiaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new ObtenerMembresiaPorIdQuery(id), cancellationToken));
    }
}
