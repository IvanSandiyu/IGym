using IGym.Application.Common.Models;
using IGym.Application.Routines.AgregarEjercicio;
using IGym.Application.Routines.ActualizarEjercicio;
using IGym.Application.Routines.CrearRutina;
using IGym.Application.Routines.DTOs;
using IGym.Application.Routines.EscanearMaquina;
using IGym.Application.Routines.EliminarEjercicio;
using IGym.Application.Routines.EliminarRutina;
using IGym.Application.Routines.HistorialCargas;
using IGym.Application.Routines.ListarRutinas;
using IGym.Application.Routines.RenombrarRutina;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace IGym.Api.Controllers;

[Route("api/portal/rutinas")]
[Authorize(Policy = "PasswordActualizada")]
public sealed class PortalRutinasController : PortalControllerBase
{
    private readonly ISender _sender;

    public PortalRutinasController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RutinaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new ListarRutinasQuery(), cancellationToken));
    }

    /// <summary>
    /// Devuelve el historial de peso y repeticiones del socio autenticado.
    /// Las fechas son inclusivas y se interpretan en la zona horaria del gimnasio.
    /// </summary>
    [HttpGet("historial")]
    [ProducesResponseType(typeof(HistorialCargasDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Historial(
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta,
        [FromQuery] string? ejercicioId,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new HistorialCargasQuery(desde, hasta, ejercicioId),
            cancellationToken));
    }

    [HttpPost]
    [ProducesResponseType(typeof(RutinaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] CrearRutinaRequest request, CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(new CrearRutinaCommand(request.Nombre), cancellationToken);

        return resultado.EsExito
            ? CreatedAtAction(nameof(Listar), null, resultado.Valor)
            : Problema(resultado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(RutinaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Renombrar(int id, [FromBody] RenombrarRutinaRequest request, CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new RenombrarRutinaCommand(id, request.Nombre), cancellationToken));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new EliminarRutinaCommand(id), cancellationToken));
    }

    [HttpPost("{id:int}/ejercicios")]
    [ProducesResponseType(typeof(RutinaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AgregarEjercicio(
        int id,
        [FromBody] AgregarEjercicioRequest request,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new AgregarEjercicioCommand(
                id,
                request.EjercicioId,
                request.Nombre,
                request.Grupo,
                request.Musculo,
                request.Equipo,
                request.GifUrl,
                request.Peso,
                request.Repeticiones),
            cancellationToken));
    }

    [HttpPut("{id:int}/ejercicios/{ejercicioId:int}")]
    [ProducesResponseType(typeof(RutinaEjercicioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActualizarEjercicio(
        int id,
        int ejercicioId,
        [FromBody] ActualizarEjercicioRequest request,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new ActualizarEjercicioCommand(id, ejercicioId, request.Peso, request.Repeticiones),
            cancellationToken));
    }

    [HttpDelete("{id:int}/ejercicios/{ejercicioId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> EliminarEjercicio(int id, int ejercicioId, CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new EliminarEjercicioCommand(id, ejercicioId),
            cancellationToken));
    }

    /// <summary>
    /// Escanea una máquina a partir de una imagen y devuelve el equipo identificado.
    /// </summary>
    [HttpPost("escanear")]
    [EnableRateLimiting("escaneo")]
    [ProducesResponseType(typeof(EscanearMaquinaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Escanear(
        [FromBody] EscanearMaquinaRequest request,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new EscanearMaquinaCommand(request.ImagenBase64),
            cancellationToken));
    }
}

public sealed record EscanearMaquinaRequest(string ImagenBase64);

public sealed record CrearRutinaRequest(string Nombre);

public sealed record RenombrarRutinaRequest(string Nombre);

public sealed record AgregarEjercicioRequest(
    string EjercicioId,
    string Nombre,
    string Grupo,
    string Musculo,
    string Equipo,
    string GifUrl,
    decimal Peso = 0,
    int Repeticiones = 0);

public sealed record ActualizarEjercicioRequest(decimal Peso, int Repeticiones);
