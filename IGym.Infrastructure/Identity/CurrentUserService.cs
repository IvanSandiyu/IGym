using System.Security.Claims;
using IGym.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace IGym.Infrastructure.Identity;

public sealed class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? UsuarioId
    {
        get
        {
            var valor = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(valor, out var id) ? id : null;
        }
    }

    public string? NombreUsuario =>
        _httpContextAccessor.HttpContext?.User.Identity?.Name;

    public bool EstaAutenticado =>
        _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;
}
