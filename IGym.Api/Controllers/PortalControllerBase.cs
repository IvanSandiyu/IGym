using IGym.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

/// <summary>
/// Base para los endpoints que consume el portal de socios.
/// </summary>
[ApiController]
[Authorize(Roles = "Socio")]
[Produces("application/json")]
public abstract class PortalControllerBase : ControllerBase
{
    protected IActionResult Responder(Resultado resultado)
    {
        return resultado.EsExito ? NoContent() : Problema(resultado);
    }

    protected IActionResult Responder<T>(Resultado<T> resultado)
    {
        return resultado.EsExito ? Ok(resultado.Valor) : Problema(resultado);
    }

    protected IActionResult Problema(Resultado resultado)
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
