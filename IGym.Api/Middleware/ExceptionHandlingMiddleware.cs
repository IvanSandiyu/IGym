using System.Text.Json;
using IGym.Application.Common.Exceptions;
using IGym.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace IGym.Api.Middleware;

/// <summary>
/// Convierte las excepciones de negocio y de validación en respuestas ProblemDetails.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidacionException ex)
        {
            await EscribirAsync(context, StatusCodes.Status400BadRequest, ex.Message, ex.Errores);
        }
        catch (DomainException ex)
        {
            await EscribirAsync(context, StatusCodes.Status400BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado al procesar {Metodo} {Ruta}",
                context.Request.Method, context.Request.Path);

            await EscribirAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Ocurrió un error inesperado. Intente nuevamente.");
        }
    }

    private static async Task EscribirAsync(
        HttpContext context,
        int codigo,
        string titulo,
        IReadOnlyDictionary<string, string[]>? errores = null)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = codigo;
        context.Response.ContentType = "application/problem+json";

        object cuerpo = errores is { Count: > 0 }
            ? new ValidationProblemDetails(errores.ToDictionary(e => e.Key, e => e.Value))
            {
                Status = codigo,
                Title = titulo
            }
            : new ProblemDetails
            {
                Status = codigo,
                Title = titulo
            };

        await context.Response.WriteAsync(JsonSerializer.Serialize(cuerpo, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
