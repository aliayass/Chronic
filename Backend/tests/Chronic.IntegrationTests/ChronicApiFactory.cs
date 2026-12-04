using Chronic.Persistence.Contexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Chronic.IntegrationTests;

/// <summary>
/// API'yi bellek içinde ayağa kaldırır: Npgsql yerine EF Core InMemory (fabrika başına benzersiz DB),
/// sahte (test-only) JWT anahtarı. Gerçek DB, ağ veya user-secrets kullanılmaz.
/// Her fabrika örneği kendi rate limiter'ına sahiptir (limiter singleton'ı host başınadır).
/// </summary>
public class ChronicApiFactory : WebApplicationFactory<Program>
{
    // Yalnızca testler için: gerçek bir sır değildir; uzunluk/placeholder kontrolünü geçmesi için >= 32 karakter.
    public const string TestJwtSecret = "integration-tests-only-dummy-signing-key-0123456789abcdef";
    public const string TestIssuer = "Chronic.API";
    public const string TestAudience = "Chronic.Client";

    private readonly string _databaseName = $"chronic-int-{Guid.NewGuid()}";

    /// <summary>Refresh token yeniden kullanım toleransı (saniye); null ise uygulama varsayılanı (30).</summary>
    public int? RefreshReuseGraceSeconds { get; init; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // "Development" değil: user-secrets yüklenmez, Swagger kapalı kalır.
        builder.UseEnvironment("Testing");

        builder.UseSetting("ConnectionStrings:DefaultConnection", "Host=unused.invalid;Database=unused;Username=unused;Password=unused");
        builder.UseSetting("Jwt:SecretKey", TestJwtSecret);
        builder.UseSetting("Jwt:Issuer", TestIssuer);
        builder.UseSetting("Jwt:Audience", TestAudience);
        builder.UseSetting("Jwt:ExpiresInMinutes", "60");
        builder.UseSetting("App:FrontendUrl", "http://localhost:3000");
        builder.UseSetting("AI:OpenAI:ApiKey", "");
        builder.UseSetting("AI:Journal:ApiKey", "");
        builder.UseSetting("Resend:ApiKey", "");

        if (RefreshReuseGraceSeconds is { } grace)
            builder.UseSetting("Jwt:RefreshReuseGraceSeconds", grace.ToString());

        builder.ConfigureServices(services =>
        {
            // Npgsql kaydını tamamen kaldır (iki sağlayıcı birlikte kayıtlı olamaz), yerine InMemory koy.
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();

            services.AddDbContext<ApplicationDbContext>(options => options.UseInMemoryDatabase(_databaseName));
        });
    }
}
