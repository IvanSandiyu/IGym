using IGym.Application.Common.Interfaces;
using IGym.Infrastructure.Identity;
using IGym.Infrastructure.Persistencia;
using IGym.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IGym.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("GymDb");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Configure la cadena de conexión 'GymDb' mediante User Secrets o la variable de entorno ConnectionStrings__GymDb.");
        }

        services.AddDbContextPool<GymDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure(3)));

        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<GymDbContext>());

        services.AddMemoryCache();

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.Configure<GeminiSettings>(configuration.GetSection(GeminiSettings.SectionName));

        services.AddHttpContextAccessor();
        services.AddSingleton(TimeProvider.System);

        services.AddSingleton<IPasswordHasher, PasswordHasherServicio>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IProveedorFechaHora, ProveedorFechaHora>();

        services.AddHttpClient();
        services.AddScoped<IVisionService, GeminiVisionService>();

        return services;
    }
}
