using IGym.Application.Memberships.ActualizarPlan;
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

    /// <summary>
    /// Actualiza nombre, precio, duración y estado de un plan. Los pagos ya
    /// registrados conservan el monto que pagaron en su momento.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(PlanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] ActualizarPlanRequest request,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(
            new ActualizarPlanCommand(
                id,
                request.Nombre,
                request.Precio,
                request.DuracionDias,
                request.Activo),
            cancellationToken));
    }
}

public sealed record ActualizarPlanRequest(
    string Nombre,
    decimal Precio,
    int DuracionDias,
    bool Activo);
