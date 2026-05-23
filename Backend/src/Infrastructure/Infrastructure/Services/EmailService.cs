using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Chronic.Application.Interfaces.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Chronic.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<EmailService> _logger;
    private readonly string _apiKey;
    private readonly string _fromAddress;

    public EmailService(HttpClient httpClient, IConfiguration configuration, ILogger<EmailService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _apiKey = configuration["Resend:ApiKey"] ?? throw new InvalidOperationException("Resend:ApiKey config eksik.");
        _fromAddress = configuration["Resend:FromAddress"] ?? "onboarding@resend.dev";

        _httpClient.BaseAddress = new Uri("https://api.resend.com");
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string resetLink, CancellationToken ct = default)
    {
        var html = $"""
            <div style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto;padding:32px;background:#0a0a0a;color:#ffffff;border-radius:16px;">
                <h1 style="color:#7c3aed;margin-bottom:8px;">Chronic</h1>
                <h2 style="font-weight:700;margin-bottom:24px;">Şifre Sıfırlama Talebi</h2>
                <p style="color:#a1a1aa;line-height:1.6;">Şifreni sıfırlamak için aşağıdaki butona tıkla. Bu bağlantı 24 saat geçerlidir.</p>
                <a href="{resetLink}"
                   style="display:inline-block;margin:24px 0;padding:14px 32px;background:linear-gradient(to right,#7c3aed,#2563eb);color:white;text-decoration:none;border-radius:12px;font-weight:bold;font-size:16px;">
                    Şifremi Sıfırla
                </a>
                <p style="color:#71717a;font-size:13px;margin-top:24px;">Bu işlemi siz yapmadıysanız bu e-postayı görmezden gelebilirsiniz.</p>
                <hr style="border-color:#27272a;margin:24px 0;" />
                <p style="color:#52525b;font-size:12px;">Chronic — Kişisel Bilgi Yönetim Sistemi</p>
            </div>
            """;

        var payload = JsonSerializer.Serialize(new
        {
            from = _fromAddress,
            to = new[] { toEmail },
            subject = "Chronic - Şifre Sıfırlama",
            html
        });

        try
        {
            using var content = new StringContent(payload, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/emails", content, ct);

            if (response.IsSuccessStatusCode)
                _logger.LogInformation("Şifre sıfırlama e-postası gönderildi: {Email}", toEmail);
            else
            {
                var body = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("Resend API hata döndü: {Status} {Body}", response.StatusCode, body);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "E-posta gönderim hatası: {Email}", toEmail);
        }
    }
}
