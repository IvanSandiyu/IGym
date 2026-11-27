namespace IGym.Application.Common.Exceptions;

/// <summary>
/// Errores producidos por los validadores de FluentValidation.
/// </summary>
public sealed class ValidacionException : Exception
{
    public ValidacionException(IReadOnlyDictionary<string, string[]> errores)
        : base("La solicitud contiene errores de validación.")
    {
        Errores = errores;
    }

    public IReadOnlyDictionary<string, string[]> Errores { get; }
}
