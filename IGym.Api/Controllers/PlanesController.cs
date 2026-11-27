using IGym.Application.Memberships.DTOs;
using IGym.Application.Memberships.ListarPlanes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

[Route("api/planes")]
public sealed class PlanesController : ApiControllerBase
{
    private readonly ISender _sender;

    public PlanesController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Lista los planes disponibles. Por defecto existe la cuota mensual de $40.000.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PlanDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] bool? soloActivos,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new ListarPlanesQuery(soloActivos), cancellationToken));
    }
}
