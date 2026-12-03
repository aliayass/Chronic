using System.Text;
using Chronic.Application.Interfaces.AI;
using Chronic.Application.Interfaces.Auth;
using Chronic.Application.Interfaces.Caching;
using Chronic.Application.Interfaces.Email;
using Chronic.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Chronic.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // JWT Authentication
        // Sır koda/repoya yazılmaz: env (Jwt__SecretKey) veya `dotnet user-secrets` ile verilir.
        var jwtSecret = configuration["Jwt:SecretKey"];
        if (string.IsNullOrWhiteSpace(jwtSecret) || jwtSecret.StartsWith("YOUR_") || jwtSecret.Length < 32)
            throw new InvalidOperationException(
                "Jwt:SecretKey yapılandırılmamış veya 32 karakterden kısa. Jwt__SecretKey ortam değişkenini ya da dotnet user-secrets'ı kullanın.");

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSecret)),
                    ClockSkew = TimeSpan.FromMinutes(1)
                };

                // SignalR WebSocket bağlantıları Authorization header gönderemez;
                // token yalnızca hub yolunda query string'den kabul edilir.
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(accessToken) && context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                            context.Token = accessToken;
                        return Task.CompletedTask;
                    }
                };
            });

        // Services
        services.AddScoped<IJwtService, JwtService>();
        services.AddHttpClient<IAIService, AIService>();
        services.AddHttpClient<IEmailService, EmailService>();
        services.AddSingleton<ICacheService, RedisCacheService>();

        return services;
    }
}
