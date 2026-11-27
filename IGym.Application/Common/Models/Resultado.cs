namespace IGym.Application.Common.Models;

/// <summary>
/// Resultado de un caso de uso, con código HTTP sugerido y errores de validación opcionales.
/// </summary>
public class Resultado
{
    public bool EsExito { get; protected init; }

    public string? Error { get; protected init; }

    public int Codigo { get; protected init; } = 200;

    public IReadOnlyDictionary<string, string[]>? Errores { get; protected init; }

    public static Resultado Ok() => new() { EsExito = true, Codigo = 200 };

    public static Resultado Falla(string error, int codigo = 400) => new()
    {
        EsExito = false,
        Error = error,
        Codigo = codigo
    };

    public static Resultado Validacion(IReadOnlyDictionary<string, string[]> errores) => new()
    {
        EsExito = false,
        Error = "La solicitud contiene errores de validación.",
        Codigo = 400,
        Errores = errores
    };
}

public sealed class Resultado<T> : Resultado
{
    public T? Valor { get; private init; }

    public static Resultado<T> Ok(T valor) => new()
    {
        EsExito = true,
        Codigo = 200,
        Valor = valor
    };

    public static new Resultado<T> Falla(string error, int codigo = 400) => new()
    {
        EsExito = false,
        Error = error,
        Codigo = codigo
    };

    public static new Resultado<T> Validacion(IReadOnlyDictionary<string, string[]> errores) => new()
    {
        EsExito = false,
        Error = "La solicitud contiene errores de validación.",
        Codigo = 400,
        Errores = errores
    };
}
