using Chronic.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace Chronic.WebAPI.Middleware;

/// <summary>
/// Yakalanmamış istisnaları RFC 7807 <see cref="ProblemDetails"/> (<c>application/problem+json</c>)
/// olarak döner. Web ve mobil istemciler tüm hatalarda aynı biçime güvenir:
/// <c>{ type, title, status, detail, instance, traceId }</c>.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            if (ex is AIServiceException)
                _logger.LogWarning("AI servisi hatası: {Message}", ex.Message); // ayrıntı AIService'te loglandı
            else
                _logger.LogError(ex, "Sunucu hatası: {Message}", ex.Message);
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var status = exception switch
        {
            KeyNotFoundException => StatusCodes.Status404NotFound,
            // Dış AI sağlayıcısı: anahtar yoksa 503, sağlayıcı/ağ hatasında 502. Mesaj kullanıcıya uygundur.
            AIServiceException { IsNotConfigured: true } => StatusCodes.Status503ServiceUnavailable,
            AIServiceException => StatusCodes.Status502BadGateway,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            // Uygulama iş kuralı hataları 400; EF Core/altyapı kaynaklı InvalidOperationException'lar 500.
            InvalidOperationException when exception.Source?.StartsWith("Microsoft.") != true
                && exception.Source?.StartsWith("Npgsql") != true => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        // 500 hatalarında iç ayrıntılar (DB, stack, bağlantı bilgisi) istemciye sızmasın.
        // Ayrıntılar yalnızca loglarda ve Development ortamında görünür.
        var isServerError = status == StatusCodes.Status500InternalServerError;
        var problem = new ProblemDetails
        {
            Status = status,
            Title = ProblemTitles.For(status),
            Detail = isServerError && !_env.IsDevelopment() ? "Beklenmeyen bir hata oluştu." : exception.Message,
            Instance = context.Request.Path
        };
        problem.Extensions["traceId"] = context.TraceIdentifier;
        if (_env.IsDevelopment() && exception.InnerException is not null)
            problem.Extensions["innerError"] = exception.InnerException.Message;

        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
    }
}

/// <summary>Hata başlıkları: istemciler <c>detail</c>'i gösterir, <c>title</c> genel sınıftır.</summary>
public static class ProblemTitles
{
    public static string For(int status) => status switch
    {
        StatusCodes.Status400BadRequest => "Geçersiz istek",
        StatusCodes.Status401Unauthorized => "Yetkisiz",
        StatusCodes.Status403Forbidden => "Erişim engellendi",
        StatusCodes.Status404NotFound => "Bulunamadı",
        StatusCodes.Status409Conflict => "Çakışma",
        StatusCodes.Status429TooManyRequests => "Çok fazla istek",
        StatusCodes.Status502BadGateway => "Dış servis hatası",
        StatusCodes.Status503ServiceUnavailable => "Servis kullanılamıyor",
        _ => "Sunucu hatası"
    };
}
