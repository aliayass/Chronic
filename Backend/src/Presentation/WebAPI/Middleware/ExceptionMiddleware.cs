using System.Net;
using System.Text.Json;

namespace Chronic.WebAPI.Middleware;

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
            _logger.LogError(ex, "Sunucu hatası: {Message}", ex.Message);
            await HandleExceptionAsync(httpContext, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var statusCode = exception switch
        {
            KeyNotFoundException => (int)HttpStatusCode.NotFound,
            UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized,
            // Uygulama iş kuralı hataları 400; EF Core/altyapı kaynaklı InvalidOperationException'lar 500.
            InvalidOperationException when exception.Source?.StartsWith("Microsoft.") != true
                && exception.Source?.StartsWith("Npgsql") != true => (int)HttpStatusCode.BadRequest,
            _ => (int)HttpStatusCode.InternalServerError
        };

        context.Response.StatusCode = statusCode;

        // 500 hatalarında iç ayrıntılar (DB, stack, bağlantı bilgisi) istemciye sızmasın.
        // Ayrıntılar yalnızca loglarda ve Development ortamında görünür.
        var isServerError = statusCode == (int)HttpStatusCode.InternalServerError;
        var response = new
        {
            statusCode,
            message = isServerError && !_env.IsDevelopment()
                ? "Beklenmeyen bir hata oluştu."
                : exception.Message,
            detail = _env.IsDevelopment() ? exception.InnerException?.Message : null
        };

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        return context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}
