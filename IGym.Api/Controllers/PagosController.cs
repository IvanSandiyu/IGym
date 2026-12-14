using IGym.Application.Common.Models;
using IGym.Application.Payments.AnularPago;
using IGym.Application.Payments.DTOs;
using IGym.Application.Payments.ListarPagos;
using IGym.Application.Payments.ObtenerPagoPorId;
using IGym.Application.Payments.RegistrarPago;
using IGym.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

[Route("api/pagos")]
public sealed class PagosController : ApiControllerBase
{
    private readonly ISender _sender;

    public PagosController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Registra un pago y genera automáticamente la membresía correspondiente.
    /// El monto se toma del plan (por defecto, cuota mensual de $40.000).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(PagoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarPagoCommand command,
        CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(command, cancellationToken);

        return resultado.EsExito
            ? CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Valor!.Id }, resultado.Valor)
            : Problema(resultado);
    }

    [HttpGet]
    [ProducesResponseType(typeof(Paginado<PagoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] int? socioId,
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta,
        [FromQuery] MedioPago? medioPago,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListarPagosQuery(socioId, desde, hasta, medioPago, pagina, tamanoPagina);
        return Responder(await _sender.Send(query, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PagoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new ObtenerPagoPorIdQuery(id), cancellationToken));
    }

    /// <summary>
    /// Anula un pago registrado por error. La membresía generada queda cancelada
    /// y el importe deja de contarse en la recaudación.
    /// </summary>
    [HttpPost("{id:int}/anular")]
    [ProducesResponseType(typeof(PagoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Anular(
        int id,
        [FromBody] AnularPagoRequest? request,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new AnularPagoCommand(id, request?.Motivo),
            cancellationToken));
    }
}

public sealed record AnularPagoRequest(string? Motivo);
