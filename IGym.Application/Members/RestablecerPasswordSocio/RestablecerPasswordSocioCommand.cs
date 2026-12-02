using IGym.Application.Common.Models;
using MediatR;

namespace IGym.Application.Members.RestablecerPasswordSocio;

/// <summary>
/// Restablece la contraseña del acceso al portal de un socio. La nueva
/// contraseña es su DNI y se le exige cambiarla en el próximo ingreso.
/// </summary>
public sealed record RestablecerPasswordSocioCommand(int SocioId) : IRequest<Resultado>;
