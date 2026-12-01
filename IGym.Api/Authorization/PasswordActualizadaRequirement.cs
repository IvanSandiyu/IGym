using Microsoft.AspNetCore.Authorization;

namespace IGym.Api.Authorization;

/// <summary>
/// Requiere que el socio autenticado ya haya cambiado su contraseña inicial.
/// </summary>
public sealed class PasswordActualizadaRequirement : IAuthorizationRequirement
{
}
