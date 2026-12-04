using System.Security.Claims;
using System.Threading.RateLimiting;
using Chronic.Application;
using Chronic.Infrastructure;
using Chronic.Persistence;
using Chronic.Persistence.Contexts;
using Chronic.WebAPI.Hubs;
using Chronic.WebAPI.Middleware;
using Chronic.WebAPI.Validation;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// --- Katman Servisleri ---
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddPersistenceServices(builder.Configuration);

// Doğrulama mesajları Türkçe, errors anahtarları camelCase (bkz. Validation/TurkishValidation.cs).
builder.Services.AddControllers(TurkishValidation.Configure)
    .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = TurkishValidation.InvalidModelStateResponse);

// Tüm hata yanıtları RFC 7807 ProblemDetails (web + mobil tek biçim): Türkçe başlık + traceId.
builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = ctx =>
{
    var problem = ctx.ProblemDetails;
    problem.Title = problem is Microsoft.AspNetCore.Mvc.ValidationProblemDetails or HttpValidationProblemDetails
        ? "Doğrulama hatası"
        : ProblemTitles.For(problem.Status ?? StatusCodes.Status500InternalServerError);
    problem.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
});

builder.Services.AddSignalR();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Chronic API",
        Version = "v1",
        Description = "Modern kişisel bilgi yönetim sistemi API'si"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "JWT token girin (yalnızca token, 'Bearer' öneki otomatik eklenir)",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });
    c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});

// --- CORS: yalnızca bilinen frontend origin'lerine izin ver ---
// App:FrontendUrl + Cors:AllowedOrigins (virgülle ayrılmış) birleştirilir.
var allowedOrigins = new[] { builder.Configuration["App:FrontendUrl"] }
    .Concat((builder.Configuration["Cors:AllowedOrigins"] ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    .Where(o => !string.IsNullOrWhiteSpace(o))
    .Select(o => o!.TrimEnd('/'))
    .Distinct()
    .ToArray();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
});

// --- Rate limiting: brute-force ve AI maliyet istismarına karşı ---
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.OnRejected = (ctx, ct) =>
    {
        var problemDetails = ctx.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
        return problemDetails.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx.HttpContext,
            ProblemDetails =
            {
                Status = StatusCodes.Status429TooManyRequests,
                Detail = "Çok fazla istek gönderildi. Lütfen biraz sonra tekrar deneyin."
            }
        });
    };

    // Giriş/kayıt/şifre sıfırlama: IP başına dakikada 10 istek
    options.AddPolicy(RateLimitPolicies.Auth, ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));

    // Oturum uçları (refresh/logout/me): IP başına dakikada 60 istek.
    // Aksiyon seviyesindeki [EnableRateLimiting] controller seviyesindeki "auth" politikasını ezer;
    // böylece sık yenilenen access token'lar giriş/kayıt kotasını tüketmez.
    options.AddPolicy(RateLimitPolicies.Session, ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 60, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));

    // AI uçları: kullanıcı başına dakikada 20 istek
    options.AddPolicy(RateLimitPolicies.AI, ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 20, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});

var app = builder.Build();

// --- Development: bekleyen EF Core migration'larını açılışta uygula ---
// Yalnızca Development + Database:AutoMigrate=true iken. Production'da migration'lar elle uygulanır (docs/MIGRATIONS.md).
if (app.Environment.IsDevelopment() && app.Configuration.GetValue("Database:AutoMigrate", false))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (db.Database.IsRelational()) // InMemory (testler) atlanır
    {
        var pending = db.Database.GetPendingMigrations().ToList();
        if (pending.Count > 0)
        {
            app.Logger.LogInformation("Bekleyen migration'lar uygulanıyor: {Migrations}", string.Join(", ", pending));
            db.Database.Migrate();
        }
    }
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Chronic v1"));
}
else
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");
app.Run();

public static class RateLimitPolicies
{
    public const string Auth = "auth";
    public const string Session = "session";
    public const string AI = "ai";
}
