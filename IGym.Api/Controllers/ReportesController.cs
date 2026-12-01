using IGym.Application.Common.Interfaces;
using IGym.Application.Reports.DTOs;
using IGym.Application.Reports.Recaudacion;
using IGym.Application.Reports.ResumenGeneral;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

[Route("api/reportes")]
[Authorize(Roles = "Administrador")]
public sealed class ReportesController : ApiControllerBase
{
    private readonly ISender _sender;
    private readonly IProveedorFechaHora _fechaHora;

    public ReportesController(ISender sender, IProveedorFechaHora fechaHora)
    {
        _sender = sender;
        _fechaHora = fechaHora;
    }

    /// <summary>
    /// Resumen para el panel de administración.
    /// </summary>
    [HttpGet("resumen")]
    [ProducesResponseType(typeof(ResumenGeneralDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Resumen(CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new ObtenerResumenGeneralQuery(), cancellationToken));
    }

    /// <summary>
    /// Recaudación entre dos fechas (por defecto, el mes actual).
    /// </summary>
    [HttpGet("recaudacion")]
    [ProducesResponseType(typeof(RecaudacionDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Recaudacion(
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta,
        CancellationToken cancellationToken)
    {
        var hoy = _fechaHora.Hoy;
        var fechaDesde = desde ?? new DateOnly(hoy.Year, hoy.Month, 1);
        var fechaHasta = hasta ?? hoy;

        return Responder(await _sender.Send(new ObtenerRecaudacionQuery(fechaDesde, fechaHasta), cancellationToken));
    }
}
