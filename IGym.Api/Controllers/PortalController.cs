using IGym.Application.Portal.DTOs;
using IGym.Application.Portal.ObtenerPerfilSocio;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

[Route("api/portal")]
[Authorize(Policy = "PasswordActualizada")]
public sealed class PortalController : PortalControllerBase
{
    private readonly ISender _sender;

    public PortalController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Devuelve los datos del socio autenticado y el estado de su membresía.
    /// </summary>
    [HttpGet("perfil")]
    [ProducesResponseType(typeof(SocioPortalDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Perfil(CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(new ObtenerPerfilSocioQuery(), cancellationToken));
    }
}
