using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chronic.IntegrationTests;

/// <summary>
/// AuthController uçları. "auth" rate limit politikası (IP başına dakikada 10 istek) testleri
/// birbirine karıştırmasın diye her test kendi fabrikasını (ve dolayısıyla kendi limiter'ını) kullanır
/// ve 10 auth isteğinin altında kalır.
/// </summary>
public class AuthTests
{
    private const string InvalidCredentialsMessage = "E-posta veya şifre hatalı.";

    [Fact]
    public async Task Register_ThenLogin_ReturnsUsableAccessToken()
    {
        using var factory = new ChronicApiFactory();
        var client = factory.CreateClient();
        var email = TestHelpers.UniqueEmail("happy");

        var registerToken = await TestHelpers.RegisterAsync(client, email);
        Assert.False(string.IsNullOrWhiteSpace(registerToken));

        var login = await TestHelpers.LoginAsync(client, email, TestHelpers.ValidPassword);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var body = await login.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);
        var accessToken = body.GetProperty("accessToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(accessToken));
        // Web istemci: refresh token gövdede değil, httpOnly çerezde (bkz. SessionTests).
        Assert.Equal(JsonValueKind.Null, body.GetProperty("refreshToken").ValueKind);
        Assert.Equal(email, body.GetProperty("email").GetString());

        // Token korumalı bir uçta gerçekten çalışıyor mu?
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/notes");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var notes = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, notes.StatusCode);
    }

    [Fact]
    public async Task Register_WithExistingEmail_ReturnsBadRequest()
    {
        using var factory = new ChronicApiFactory();
        var client = factory.CreateClient();
        var email = TestHelpers.UniqueEmail("dup");

        await TestHelpers.RegisterAsync(client, email);

        var second = await client.PostAsJsonAsync("/api/auth/register", new
        {
            firstName = "Test",
            lastName = "User",
            email,
            password = TestHelpers.ValidPassword
        });
        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    [Fact]
    public async Task Login_WithWrongPasswordOrUnknownEmail_ReturnsSameGenericMessage()
    {
        using var factory = new ChronicApiFactory();
        var client = factory.CreateClient();
        var email = TestHelpers.UniqueEmail("wrongpw");
        await TestHelpers.RegisterAsync(client, email);

        var wrongPassword = await TestHelpers.LoginAsync(client, email, "WrongPass999");
        Assert.Equal(HttpStatusCode.Unauthorized, wrongPassword.StatusCode);
        Assert.Equal(InvalidCredentialsMessage, await TestHelpers.ReadStringAsync(wrongPassword, "detail"));

        var unknownEmail = await TestHelpers.LoginAsync(client, TestHelpers.UniqueEmail("nobody"), TestHelpers.ValidPassword);
        Assert.Equal(HttpStatusCode.Unauthorized, unknownEmail.StatusCode);
        Assert.Equal(InvalidCredentialsMessage, await TestHelpers.ReadStringAsync(unknownEmail, "detail"));
    }

    [Fact]
    public async Task Login_AfterFiveFailedAttempts_IsLockedOutEvenWithCorrectPassword()
    {
        using var factory = new ChronicApiFactory();
        var client = factory.CreateClient();
        var email = TestHelpers.UniqueEmail("lockout");
        await TestHelpers.RegisterAsync(client, email); // 1 auth isteği

        for (var i = 0; i < 5; i++) // 5 auth isteği
        {
            var failed = await TestHelpers.LoginAsync(client, email, "WrongPass999");
            Assert.Equal(HttpStatusCode.Unauthorized, failed.StatusCode);
        }

        // Doğru şifre bile artık reddedilir (toplam 7 istek, limitin altında).
        var locked = await TestHelpers.LoginAsync(client, email, TestHelpers.ValidPassword);
        Assert.Equal(HttpStatusCode.Unauthorized, locked.StatusCode);
        var body = await locked.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);
        Assert.False(body.TryGetProperty("accessToken", out _));
        Assert.NotEqual(InvalidCredentialsMessage, body.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task AuthEndpoints_EleventhRequestWithinAMinute_Returns429()
    {
        // Ayrı fabrika = taze limiter; diğer testlerin kotasını etkilemez.
        using var factory = new ChronicApiFactory();
        var client = factory.CreateClient();
        var email = TestHelpers.UniqueEmail("ratelimit");

        for (var i = 0; i < 10; i++)
        {
            var response = await TestHelpers.LoginAsync(client, email, TestHelpers.ValidPassword);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        var eleventh = await TestHelpers.LoginAsync(client, email, TestHelpers.ValidPassword);
        Assert.Equal(HttpStatusCode.TooManyRequests, eleventh.StatusCode);

        // Politika controller seviyesinde: diğer auth uçları da aynı kotayı paylaşır.
        var register = await client.PostAsJsonAsync("/api/auth/register", new
        {
            firstName = "Test",
            lastName = "User",
            email,
            password = TestHelpers.ValidPassword
        });
        Assert.Equal(HttpStatusCode.TooManyRequests, register.StatusCode);

        // Oturum uçları ayrı "session" politikasındadır: refresh "auth" kotasından sayılmaz.
        var refresh = await client.PostAsync("/api/auth/refresh", null);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }
}
