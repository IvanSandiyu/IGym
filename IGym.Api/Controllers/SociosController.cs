using IGym.Application.Common.Models;
using IGym.Application.Members.ActualizarSocio;
using IGym.Application.Members.CambiarEstadoProfesor;
using IGym.Application.Members.CambiarEstadoSocio;
using IGym.Application.Members.CrearSocio;
using IGym.Application.Members.DTOs;
using IGym.Application.Members.ListarSocios;
using IGym.Application.Members.ObtenerSocioPorDocumento;
using IGym.Application.Members.ObtenerSocioPorId;
using IGym.Application.Members.RestablecerPasswordSocio;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

[Route("api/socios")]
public sealed class SociosController : ApiControllerBase
{
    private readonly ISender _sender;

    public SociosController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Registra un nuevo socio. Solo se requiere DNI, nombre, apellido y teléfono.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SocioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Crear([FromBody] CrearSocioCommand command, CancellationToken cancellationToken)
    {
        var resultado = await _sender.Send(command, cancellationToken);

        return resultado.EsExito
            ? CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Valor!.Id }, resultado.Valor)
            : Problema(resultado);
    }

    /// <summary>
    /// Lista socios con búsqueda por DNI, nombre o apellido.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Paginado<SocioDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] string? buscar,
        [FromQuery] bool? soloActivos,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListarSociosQuery(buscar, soloActivos, pagina, tamanoPagina);
        return Responder(await _sender.Send(query, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SocioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorId(int id, CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new ObtenerSocioPorIdQuery(id), cancellationToken));
    }

    /// <summary>
    /// Busca un socio por DNI (útil para la recepción).
    /// </summary>
    [HttpGet("dni/{documento}")]
    [ProducesResponseType(typeof(SocioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObtenerPorDocumento(string documento, CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new ObtenerSocioPorDocumentoQuery(documento), cancellationToken));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(SocioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarSocioRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActualizarSocioCommand(id, request.Nombre, request.Apellido, request.Telefono, request.Email, request.EsProfesor);
        return Responder(await _sender.Send(command, cancellationToken));
    }

    /// <summary>
    /// Activa o desactiva un socio (baja lógica).
    /// </summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarEstado(
        int id,
        [FromBody] CambiarEstadoSocioRequest request,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new CambiarEstadoSocioCommand(id, request.Activo), cancellationToken));
    }

    /// <summary>
    /// Restablece la contraseña del portal del socio a su DNI y obliga a
    /// cambiarla en el próximo ingreso.
    /// </summary>
    [HttpPost("{id:int}/restablecer-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestablecerPassword(
        int id,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new RestablecerPasswordSocioCommand(id),
            cancellationToken));
    }

    /// <summary>
    /// Marca o desmarca a un socio como profesor (no abona cuota).
    /// </summary>
    [HttpPatch("{id:int}/profesor")]
    [ProducesResponseType(typeof(SocioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CambiarProfesor(
        int id,
        [FromBody] CambiarEstadoProfesorRequest request,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new CambiarEstadoProfesorCommand(id, request.EsProfesor),
            cancellationToken));
    }
}

public sealed record CambiarEstadoProfesorRequest(bool EsProfesor);

public sealed record ActualizarSocioRequest(
    string Nombre,
    string Apellido,
    string Telefono,
    string? Email = null,
    bool? EsProfesor = null);

public sealed record CambiarEstadoSocioRequest(bool Activo);
