using IGym.Application.Common.Interfaces;
using IGym.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace IGym.Api.Authorization;

public sealed class PasswordActualizadaHandler : AuthorizationHandler<PasswordActualizadaRequirement>
{
    private readonly IApplicationDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public PasswordActualizadaHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PasswordActualizadaRequirement requirement)
    {
        // Solo aplica a socios; otros roles pasan.
        if (!context.User.IsInRole("Socio"))
        {
            context.Succeed(requirement);
            return;
        }

        var usuarioId = _currentUser.UsuarioId;
        if (usuarioId is null)
        {
            context.Fail();
            return;
        }

        var debeCambiar = await _db.Usuarios
            .Where(u => u.Id == usuarioId)
            .Select(u => u.DebeCambiarPassword)
            .FirstOrDefaultAsync();

        if (debeCambiar)
        {
            context.Fail();
        }
        else
        {
            context.Succeed(requirement);
        }
    }
}
