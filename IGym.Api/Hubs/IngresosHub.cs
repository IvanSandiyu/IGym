using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace IGym.Api.Hubs;

/// <summary>
/// Canal en tiempo real que recibe el panel de administración para enterarse de
/// los ingresos registrados desde el kiosco sin tener que recargar la página.
/// </summary>
[Authorize(Roles = "Administrador,Recepcion")]
public sealed class IngresosHub : Hub
{
}
