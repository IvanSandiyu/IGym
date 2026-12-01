using IGym.Application.Auth.DTOs;
using IGym.Application.Portal.CambiarPasswordSocio;
using IGym.Application.Portal.LoginSocio;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace IGym.Api.Controllers;

[Route("api/portal/auth")]
public sealed class PortalAuthController : PortalControllerBase
{
    private readonly ISender _sender;

    public PortalAuthController(ISender sender)
    {
        _sender = sender;
    }

    /// <summary>
    /// Inicia sesión en el portal de socios con DNI y contraseña.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Login(
        [FromBody] LoginSocioCommand command,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(command, cancellationToken));
    }

    /// <summary>
    /// Cambia la contraseña del socio autenticado.
    /// </summary>
    [HttpPost("cambiar-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CambiarPassword(
        [FromBody] CambiarPasswordSocioCommand command,
        CancellationToken cancellationToken)
    {
        return Responder(await _sender.Send(command, cancellationToken));
    }
}
