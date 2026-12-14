using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using IGym.Api.Hubs;
using IGym.Api.Middleware;
using IGym.Application;
using IGym.Infrastructure;
using IGym.Infrastructure.Identity;
using IGym.Infrastructure.Persistencia;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Threading.RateLimiting;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Canal en tiempo real para que el panel reciba los ingresos del kiosco al instante.
builder.Services.AddSignalR();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "IGym API",
        Version = "v1",
        Description = "API de gestión de socios, membresías, pagos e ingresos del gimnasio."
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token JWT obtenido en POST /api/auth/login."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var jwtSettings = builder.Configuration
    .GetSection(JwtSettings.SectionName)
    .Get<JwtSettings>() ?? new JwtSettings();

if (string.IsNullOrWhiteSpace(jwtSettings.Key) || jwtSettings.Key.Length < 32)
{
    throw new InvalidOperationException(
        "Configure Jwt:Key mediante User Secrets o la variable de entorno Jwt__Key con al menos 32 caracteres.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = contexto =>
            {
                // El navegador no puede enviar el header Authorization al abrir un
                // WebSocket, así que SignalR manda el token como ?access_token=...
                var token = contexto.Request.Query["access_token"].ToString();

                if (!string.IsNullOrWhiteSpace(token) &&
                    contexto.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                {
                    contexto.Token = token;
                }

                return Task.CompletedTask;
            },
            OnChallenge = async contexto =>
            {
                contexto.HandleResponse();
                contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
                contexto.Response.ContentType = "application/problem+json";

                await contexto.Response.WriteAsJsonAsync(new
                {
                    status = StatusCodes.Status401Unauthorized,
                    title = "No autenticado. Inicie sesión y envíe el token Bearer."
                });
            },
            OnTokenValidated = async contexto =>
            {
                // Revalida que el usuario y su socio (si aplica) sigan activos:
                // una baja deja de operar aunque el token todavía no haya vencido.
                var userIdClaim = contexto.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? contexto.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

                if (!int.TryParse(userIdClaim, out var userId))
                {
                    contexto.Fail("Token inválido.");
                    return;
                }

                var db = contexto.HttpContext.RequestServices
                    .GetService(typeof(IGym.Application.Common.Interfaces.IApplicationDbContext))
                    as IGym.Application.Common.Interfaces.IApplicationDbContext;

                if (db is null)
                {
                    return;
                }

                var usuario = await db.Usuarios
                    .AsNoTracking()
                    .Where(u => u.Id == userId)
                    .Select(u => new
                    {
                        u.Activo,
                        u.Rol,
                        SocioActivo = u.Socio != null ? (bool?)u.Socio.Activo : null
                    })
                    .FirstOrDefaultAsync();

                if (usuario is null || !usuario.Activo)
                {
                    contexto.Fail("El usuario está desactivado.");
                    return;
                }

                if (usuario.Rol == IGym.Domain.Enums.RolUsuario.Socio && usuario.SocioActivo is not true)
                {
                    contexto.Fail("El socio está desactivado.");
                }
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PasswordActualizada", policy =>
        policy.Requirements.Add(new IGym.Api.Authorization.PasswordActualizadaRequirement()));
});

builder.Services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    IGym.Api.Authorization.PasswordActualizadaHandler>();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    // El escaneo con IA consume cuota externa: se limita por usuario, no solo por IP.
    options.AddPolicy("escaneo", context =>
    {
        var usuarioId = context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? context.User?.FindFirstValue(JwtRegisteredClaimNames.Sub)
                        ?? "anonimo";

        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: $"escaneo:{usuarioId}",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(10),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });
});

// Orígenes permitidos: dominio de Vercel en producción y localhost para pruebas locales.
// Se configuran en appsettings.json -> Cors:AllowedOrigins (o Cors__AllowedOrigins__N por entorno).
var corsOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(options =>
    options.AddPolicy("AngularDev", policy => policy
        .WithOrigins(corsOrigins)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

var app = builder.Build();

// Soporte para proxy/reverse proxy (X-Forwarded-*).
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "IGym API v1");
        options.RoutePrefix = "swagger";
    });
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AngularDev");

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

// Headers de seguridad básicos.
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    // La cámara se necesita para el escaneo de máquinas; se permite solo en este origen.
    context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=(self)";
    await next();
});

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();
app.MapHub<IngresosHub>("/hubs/ingresos");

app.MapGet("/health", () => Results.Ok(new
{
    estado = "ok",
    fechaUtc = DateTime.UtcNow
})).AllowAnonymous();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<GymDbContext>();

    // En tiempo de diseño (dotnet ef) no se debe conectar ni sembrar la base.
    if (!EF.IsDesignTime)
    {
        var autoMigrate = app.Configuration.GetValue("Database:AutoMigrate", true);

        if (autoMigrate)
        {
            // MigrateAsync crea la base de datos si no existe y aplica las migraciones pendientes.
            // En producción con varias instancias conviene correrlo como paso aparte.
            await db.Database.MigrateAsync();
            await GymDbSeeder.SeedAsync(scope.ServiceProvider);
        }
    }
}

app.Run();
