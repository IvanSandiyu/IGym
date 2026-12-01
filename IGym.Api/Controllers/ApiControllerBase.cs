using IGym.Application.Common.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Controllers;

[ApiController]
[Authorize(Roles = "Administrador,Recepcion")]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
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
