using IGym.Application.Checkins.DTOs;
using IGym.Application.Checkins.ListarIngresos;
using IGym.Application.Checkins.RegistrarIngreso;
using IGym.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

[Route("api/checkins")]
public sealed class CheckinsController : ApiControllerBase
{
    private readonly ISender _sender;

    public CheckinsController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Registra el ingreso de un socio a partir de su DNI.
    /// Devuelve 200 con Autorizado=true o false y el motivo del rechazo.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(RegistrarIngresoResultadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarIngresoCommand command,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(command, cancellationToken));
    }

    [HttpGet]
    [ProducesResponseType(typeof(Paginado<IngresoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] DateOnly? fecha,
        [FromQuery] int? socioId,
        [FromQuery] bool? soloAutorizados,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListarIngresosQuery(fecha, socioId, soloAutorizados, pagina, tamanoPagina);
        return Responder(await _sender.Send(query, cancellationToken));
    }
}
