using IGym.Api.Hubs;
using IGym.Api.Realtime;
using IGym.Application.Checkins.DTOs;
using IGym.Application.Checkins.ListarIngresos;
using IGym.Application.Checkins.RegistrarIngreso;
using IGym.Application.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace IGym.Api.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
[Route("api/checkins")]
public sealed class CheckinsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IHubContext<IngresosHub> _hub;
    private readonly ILogger<CheckinsController> _logger;

    public CheckinsController(
        ISender sender,
        IHubContext<IngresosHub> hub,
        ILogger<CheckinsController> logger)
    {
        _sender = sender;
        _hub = hub;
        _logger = logger;
    }

    /// <summary>
    /// Registra el ingreso de un socio a partir de su DNI.
    /// Cualquier sesión autenticada puede registrar ingresos; el panel consume el historial en tiempo real.
    /// Devuelve 200 con Autorizado=true o false y el motivo del rechazo.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(RegistrarIngresoResultadoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarIngresoCommand command,
        CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(command, cancellationToken);

        if (resultado.EsExito && resultado.Valor is { } ingreso)
        {
            await NotificarIngresoAsync(command.Documento, ingreso, cancellationToken);
        }

        return Responder(resultado);
    }

    /// <summary>
    /// Historial de ingresos para administración y recepción.
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Administrador,Recepcion")]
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

    /// <summary>
    /// Notifica a los paneles conectados. Un fallo de la notificación no debe
    /// hacer fallar el ingreso que ya quedó guardado.
    /// </summary>
    private async Task NotificarIngresoAsync(
        string documento,
        RegistrarIngresoResultadoDto ingreso,
        CancellationToken cancellationToken)
    {
        var evento = new IngresoRegistradoEvento(
            ingreso.IngresoId,
            ingreso.Autorizado,
            documento,
            ingreso.Socio?.Id,
            ingreso.Socio?.NombreCompleto,
            DateTime.UtcNow,
            ingreso.Mensaje);

        try
        {
            await _hub.Clients.All.SendAsync("ingresoRegistrado", evento, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "No se pudo notificar en tiempo real el ingreso {IngresoId}.",
                ingreso.IngresoId);
        }
    }

    private IActionResult Responder(Resultado resultado)
    {
        return resultado.EsExito ? NoContent() : Problema(resultado);
    }

    private IActionResult Responder<T>(Resultado<T> resultado)
    {
        return resultado.EsExito ? Ok(resultado.Valor) : Problema(resultado);
    }

    private IActionResult Problema(Resultado resultado)
    {
        if (resultado.Errores is { Count: > 0 })
        {
            var detalles = new ValidationProblemDetails(
                resultado.Errores.ToDictionary(e => e.Key, e => e.Value))
            {
                Status = resultado.Codigo,
                Title = resultado.Error
            };

            return ValidationProblem(detalles);
        }

        return Problem(statusCode: resultado.Codigo, title: resultado.Error);
    }
}
