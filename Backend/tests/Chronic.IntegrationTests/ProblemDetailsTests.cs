using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chronic.IntegrationTests;

/// <summary>
/// Hata sözleşmesi: tüm hata yanıtları RFC 7807 <c>application/problem+json</c>
/// (<c>status</c>, Türkçe <c>title</c>, <c>detail</c>, <c>traceId</c>). Web ve mobil buna güvenir.
/// Her test kendi fabrikasını kullanır (rate limit kotası paylaşılmaz).
/// </summary>
public class ProblemDetailsTests
{
    private static async Task<JsonElement> AssertProblemAsync(HttpResponseMessage response, HttpStatusCode status, string title)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);
        Assert.Equal((int)status, body.GetProperty("status").GetInt32());
        Assert.Equal(title, body.GetProperty("title").GetString());
        Assert.False(string.IsNullOrEmpty(body.GetProperty("traceId").GetString()));
        return body;
    }

    [Fact]
    public async Task InvalidLogin_Returns401Problem_WithDetail()
    {
        using var factory = new ChronicApiFactory();
        using var client = factory.CreateClient();

        var response = await TestHelpers.LoginAsync(client, TestHelpers.UniqueEmail("nobody"), "WrongPass123");

        var body = await AssertProblemAsync(response, HttpStatusCode.Unauthorized, "Yetkisiz");
        Assert.Equal("E-posta veya şifre hatalı.", body.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task DuplicateRegistration_Returns400Problem_WithDetail()
    {
        using var factory = new ChronicApiFactory();
        using var client = factory.CreateClient();
        var email = TestHelpers.UniqueEmail("dup");
        await TestHelpers.RegisterAsync(client, email);

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { firstName = "A", lastName = "B", email, password = TestHelpers.ValidPassword });

        var body = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Geçersiz istek");
        Assert.False(string.IsNullOrEmpty(body.GetProperty("detail").GetString()));
    }

    [Fact]
    public async Task ValidationError_Returns400Problem_WithFieldErrors()
    {
        using var factory = new ChronicApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { firstName = "A", lastName = "B", email = "not-an-email", password = "short" });

        var body = await AssertProblemAsync(response, HttpStatusCode.BadRequest, "Doğrulama hatası");
        var errors = body.GetProperty("errors");
        Assert.True(errors.TryGetProperty("email", out _));
        Assert.True(errors.TryGetProperty("password", out _));
    }

    [Fact]
    public async Task MissingResource_Returns404Problem()
    {
        using var factory = new ChronicApiFactory();
        using var anonymous = factory.CreateClient();
        var token = await TestHelpers.RegisterAsync(anonymous, TestHelpers.UniqueEmail("nf"));
        using var client = TestHelpers.CreateAuthorizedClient(factory, token);

        var response = await client.GetAsync($"/api/journals/{Guid.NewGuid()}");

        await AssertProblemAsync(response, HttpStatusCode.NotFound, "Bulunamadı");
    }

    [Fact]
    public async Task RateLimited_Returns429Problem()
    {
        using var factory = new ChronicApiFactory();
        using var client = factory.CreateClient();

        HttpResponseMessage? last = null;
        for (var i = 0; i < 11; i++)
            last = await TestHelpers.LoginAsync(client, TestHelpers.UniqueEmail("rl"), "WrongPass123");

        var body = await AssertProblemAsync(last!, HttpStatusCode.TooManyRequests, "Çok fazla istek");
        Assert.False(string.IsNullOrEmpty(body.GetProperty("detail").GetString()));
    }
}
