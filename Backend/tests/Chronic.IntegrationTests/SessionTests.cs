using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Chronic.Persistence.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Chronic.IntegrationTests;

/// <summary>
/// Refresh token tabanlı oturumlar: web (httpOnly <c>chronic_rt</c> çerezi) ve mobil (<c>X-Client: mobile</c>,
/// token gövdede). Çerezler elle yönetilir (HandleCookies=false): test sunucusu http olduğundan Secure çerez
/// otomatik geri gönderilmez, ayrıca Set-Cookie başlıklarının kendisi de doğrulanır.
/// </summary>
public class SessionTests
{
    private const string CookieName = "chronic_rt";
    private const string SessionExpiredMessage = "Oturum süresi doldu. Lütfen tekrar giriş yapın.";

    // ── Yardımcılar ─────────────────────────────────────────

    private static HttpClient CreateClient(ChronicApiFactory factory)
        => factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });

    private static HttpRequestMessage Post(string url, bool mobile = false, string? cookie = null, object? body = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, url);
        if (mobile) request.Headers.Add("X-Client", "Mobile"); // büyük/küçük harf duyarsız
        if (cookie is not null) request.Headers.Add("Cookie", $"{CookieName}={cookie}");
        if (body is not null) request.Content = JsonContent.Create(body);
        return request;
    }

    private static Task<HttpResponseMessage> LoginAsync(HttpClient client, string email, bool mobile = false)
        => client.SendAsync(Post("/api/auth/login", mobile, body: new { email, password = TestHelpers.ValidPassword }));

    private static Task<HttpResponseMessage> RefreshWithCookieAsync(HttpClient client, string cookie)
        => client.SendAsync(Post("/api/auth/refresh", cookie: cookie));

    private static Task<HttpResponseMessage> RefreshMobileAsync(HttpClient client, string refreshToken)
        => client.SendAsync(Post("/api/auth/refresh", mobile: true, body: new { refreshToken }));

    private static string? GetSetCookie(HttpResponseMessage response)
        => response.Headers.TryGetValues("Set-Cookie", out var values)
            ? values.FirstOrDefault(v => v.StartsWith(CookieName + "=", StringComparison.Ordinal))
            : null;

    private static string GetCookieValue(HttpResponseMessage response)
    {
        var header = GetSetCookie(response);
        Assert.NotNull(header);
        var value = header![(CookieName.Length + 1)..].Split(';')[0];
        Assert.False(string.IsNullOrEmpty(value));
        return value;
    }

    private static void AssertCookieDeleted(HttpResponseMessage response)
    {
        var header = GetSetCookie(response);
        Assert.NotNull(header);
        Assert.StartsWith(CookieName + "=;", header);
        Assert.Contains("expires=Thu, 01 Jan 1970", header, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/auth", header, StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
        => await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);

    private static async Task<string> ReadMobileRefreshTokenAsync(HttpResponseMessage response)
    {
        var token = (await ReadJsonAsync(response)).GetProperty("refreshToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));
        return token!;
    }

    private static async Task<HttpResponseMessage> GetMeAsync(HttpClient client, string? accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        if (accessToken is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return await client.SendAsync(request);
    }

    private static async Task AssertSessionExpiredAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(SessionExpiredMessage, await TestHelpers.ReadStringAsync(response, "detail"));
    }

    /// <summary>Kayıt + mobil giriş; mobil refresh token'ı döner (2 auth isteği).</summary>
    private static async Task<string> RegisterAndMobileLoginAsync(HttpClient client, string email)
    {
        await TestHelpers.RegisterAsync(client, email);
        var login = await LoginAsync(client, email, mobile: true);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        return await ReadMobileRefreshTokenAsync(login);
    }

    // ── Login: web vs mobil ─────────────────────────────────

    [Fact]
    public async Task WebLogin_SetsHttpOnlyStrictCookie_AndReturnsNullRefreshTokenInBody()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var email = TestHelpers.UniqueEmail("weblogin");
        await TestHelpers.RegisterAsync(client, email);

        var before = DateTimeOffset.UtcNow;
        var login = await LoginAsync(client, email);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var cookie = GetSetCookie(login);
        Assert.NotNull(cookie);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/auth", cookie, StringComparison.Ordinal); // küçük harf: Next.js rewrite yolu
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase); // Testing ortamında varsayılan true
        Assert.Contains("max-age=", cookie, StringComparison.OrdinalIgnoreCase);

        var body = await ReadJsonAsync(login);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("refreshToken").ValueKind);
        Assert.Equal(email, body.GetProperty("email").GetString());
        Assert.Equal("Test User", body.GetProperty("fullName").GetString());

        // accessTokenExpiresAt = JWT'nin exp değeri (ISO-8601 UTC)
        var expiresRaw = body.GetProperty("accessTokenExpiresAt").GetString()!;
        Assert.EndsWith("Z", expiresRaw);
        var expiresAt = DateTimeOffset.Parse(expiresRaw);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(body.GetProperty("accessToken").GetString());
        Assert.Equal(new DateTimeOffset(jwt.ValidTo, TimeSpan.Zero), expiresAt);
        Assert.InRange(expiresAt, before.AddMinutes(59), before.AddMinutes(61)); // fabrika: 60 dk
    }

    [Fact]
    public async Task MobileLogin_ReturnsRefreshTokenInBody_WithoutCookie()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var email = TestHelpers.UniqueEmail("mobilelogin");
        await TestHelpers.RegisterAsync(client, email);

        var login = await LoginAsync(client, email, mobile: true);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Null(GetSetCookie(login));
        var body = await ReadJsonAsync(login);
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("refreshToken").GetString()));
        Assert.EndsWith("Z", body.GetProperty("accessTokenExpiresAt").GetString());
    }

    [Fact]
    public async Task MobileRegister_ReturnsRefreshTokenInBody_WithoutCookie()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);

        var register = await client.SendAsync(Post("/api/auth/register", mobile: true, body: new
        {
            firstName = "Test",
            lastName = "User",
            email = TestHelpers.UniqueEmail("mobilereg"),
            password = TestHelpers.ValidPassword
        }));

        Assert.Equal(HttpStatusCode.Created, register.StatusCode);
        Assert.Null(GetSetCookie(register));
        var token = await ReadMobileRefreshTokenAsync(register);
        Assert.Equal(HttpStatusCode.OK, (await RefreshMobileAsync(client, token)).StatusCode);
    }

    // ── Refresh ─────────────────────────────────────────────

    [Fact]
    public async Task WebRefresh_ViaCookie_RotatesToken_AndNewAccessTokenWorks()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var email = TestHelpers.UniqueEmail("webrefresh");
        await TestHelpers.RegisterAsync(client, email);
        var login = await LoginAsync(client, email);
        var cookie = GetCookieValue(login);

        // Gövdesiz istek (axios'un veri göndermediği durum)
        var refresh = await RefreshWithCookieAsync(client, cookie);
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        var newCookie = GetCookieValue(refresh);
        Assert.NotEqual(cookie, newCookie);

        var body = await ReadJsonAsync(refresh);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("refreshToken").ValueKind);
        var me = await GetMeAsync(client, body.GetProperty("accessToken").GetString());
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        Assert.Equal(email, await TestHelpers.ReadStringAsync(me, "email"));

        // Boş JSON gövdesi + çerez: çereze düşer.
        var again = await client.SendAsync(Post("/api/auth/refresh", cookie: newCookie, body: new { }));
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.NotEqual(newCookie, GetCookieValue(again));
    }

    [Fact]
    public async Task MobileRefresh_ViaBody_RotatesToken_AndNewAccessTokenWorks()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var email = TestHelpers.UniqueEmail("mobilerefresh");
        var token = await RegisterAndMobileLoginAsync(client, email);

        var refresh = await RefreshMobileAsync(client, token);
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        Assert.Null(GetSetCookie(refresh));
        var body = await ReadJsonAsync(refresh);
        var newToken = body.GetProperty("refreshToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(newToken));
        Assert.NotEqual(token, newToken);

        var me = await GetMeAsync(client, body.GetProperty("accessToken").GetString());
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
    }

    [Fact]
    public async Task ReusedTokenAfterGraceWindow_Returns401_AndRevokesWholeFamily()
    {
        using var factory = new ChronicApiFactory { RefreshReuseGraceSeconds = 0 };
        var client = CreateClient(factory);
        var original = await RegisterAndMobileLoginAsync(client, TestHelpers.UniqueEmail("reuse"));

        var rotated = await RefreshMobileAsync(client, original);
        Assert.Equal(HttpStatusCode.OK, rotated.StatusCode);
        var newest = await ReadMobileRefreshTokenAsync(rotated);

        // Eski (döndürülmüş) token tekrar kullanıldı → çalıntı varsayılır.
        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, original));

        // Ailedeki en yeni token da artık geçersiz.
        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, newest));
    }

    [Fact]
    public async Task ReusedTokenWithinGraceWindow_IssuesNewTokenInSameFamily()
    {
        using var factory = new ChronicApiFactory(); // varsayılan tolerans: 30 sn
        var client = CreateClient(factory);
        var original = await RegisterAndMobileLoginAsync(client, TestHelpers.UniqueEmail("grace"));

        var first = await RefreshMobileAsync(client, original);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var firstToken = await ReadMobileRefreshTokenAsync(first);

        // Yanıtı kaybolan istemci aynı token'la yeniden dener / iki sekme yarışır.
        var retry = await RefreshMobileAsync(client, original);
        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        var retryToken = await ReadMobileRefreshTokenAsync(retry);
        Assert.NotEqual(firstToken, retryToken);

        // Her iki yeni token da geçerli kalır.
        Assert.Equal(HttpStatusCode.OK, (await RefreshMobileAsync(client, firstToken)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await RefreshMobileAsync(client, retryToken)).StatusCode);
    }

    [Fact]
    public async Task RotatedTokenWithinGrace_IsRejected_AfterFamilyWasRevokedForReuse()
    {
        using var factory = new ChronicApiFactory { RefreshReuseGraceSeconds = 3600 }; // tolerans penceresi içinde kalınır
        var client = CreateClient(factory);
        var t0 = await RegisterAndMobileLoginAsync(client, TestHelpers.UniqueEmail("graceafterreuse"));

        // t0 → t1; tolerans içinde t0 tekrar → t2 (t1 ve t2 aktif, t0 "rotated").
        var t1 = await ReadMobileRefreshTokenAsync(await RefreshMobileAsync(client, t0));
        var t2 = await ReadMobileRefreshTokenAsync(await RefreshMobileAsync(client, t0));

        // t1 çıkışla iptal edilir, sonra tekrar sunulur → yeniden kullanım: aile (t2) "reuse-detected".
        Assert.Equal(HttpStatusCode.NoContent,
            (await client.SendAsync(Post("/api/auth/logout", mobile: true, body: new { refreshToken = t1 }))).StatusCode);
        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, t1));
        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, t2));

        // t0 hâlâ tolerans penceresinde "rotated" olsa da kapatılmış aileyi canlandıramaz.
        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, t0));
    }

    [Fact]
    public async Task RotatedTokenWithinGrace_IsRejected_AfterLogout()
    {
        using var factory = new ChronicApiFactory { RefreshReuseGraceSeconds = 3600 };
        var client = CreateClient(factory);
        var t0 = await RegisterAndMobileLoginAsync(client, TestHelpers.UniqueEmail("graceafterlogout"));
        var t1 = await ReadMobileRefreshTokenAsync(await RefreshMobileAsync(client, t0));

        Assert.Equal(HttpStatusCode.NoContent,
            (await client.SendAsync(Post("/api/auth/logout", mobile: true, body: new { refreshToken = t1 }))).StatusCode);

        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, t0));
    }

    [Fact]
    public async Task Refresh_WithMissingOrUnknownToken_Returns401WithMessage()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);

        // Web, token yok
        var missing = await client.SendAsync(Post("/api/auth/refresh"));
        await AssertSessionExpiredAsync(missing);
        AssertCookieDeleted(missing);

        // Web, bilinmeyen çerez
        var unknownCookie = await RefreshWithCookieAsync(client, "not-a-real-token");
        await AssertSessionExpiredAsync(unknownCookie);
        AssertCookieDeleted(unknownCookie);

        // Mobil, bilinmeyen gövde token'ı: çerez dokunulmaz
        var unknownBody = await RefreshMobileAsync(client, "not-a-real-token");
        await AssertSessionExpiredAsync(unknownBody);
        Assert.Null(GetSetCookie(unknownBody));
    }

    [Fact]
    public async Task Refresh_ForLockedOutUser_Returns401()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var email = TestHelpers.UniqueEmail("lockedrefresh");
        var token = await RegisterAndMobileLoginAsync(client, email); // 2 auth isteği

        for (var i = 0; i < 5; i++) // 5 auth isteği → hesap kilitlenir
            await client.SendAsync(Post("/api/auth/login", body: new { email, password = "WrongPass999" }));

        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, token));
    }

    // ── Logout ──────────────────────────────────────────────

    [Fact]
    public async Task WebLogout_RevokesToken_AndDeletesCookie()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var email = TestHelpers.UniqueEmail("weblogout");
        await TestHelpers.RegisterAsync(client, email);
        var login = await LoginAsync(client, email);
        var cookie = GetCookieValue(login);
        var accessToken = (await ReadJsonAsync(login)).GetProperty("accessToken").GetString();

        // Frontend bearer + çerez birlikte gönderir.
        var logoutRequest = Post("/api/auth/logout", cookie: cookie);
        logoutRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        var logout = await client.SendAsync(logoutRequest);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        AssertCookieDeleted(logout);

        await AssertSessionExpiredAsync(await RefreshWithCookieAsync(client, cookie));
    }

    [Fact]
    public async Task MobileLogout_RevokesBodyToken()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var token = await RegisterAndMobileLoginAsync(client, TestHelpers.UniqueEmail("mobilelogout"));

        var logout = await client.SendAsync(Post("/api/auth/logout", mobile: true, body: new { refreshToken = token }));
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);

        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, token));
    }

    [Fact]
    public async Task Logout_WithoutOrWithUnknownToken_Returns204()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);

        var noToken = await client.SendAsync(Post("/api/auth/logout"));
        Assert.Equal(HttpStatusCode.NoContent, noToken.StatusCode);
        AssertCookieDeleted(noToken);

        var unknown = await client.SendAsync(Post("/api/auth/logout", cookie: "not-a-real-token"));
        Assert.Equal(HttpStatusCode.NoContent, unknown.StatusCode);
    }

    // ── Şifre sıfırlama ─────────────────────────────────────

    [Fact]
    public async Task PasswordReset_RevokesAllRefreshTokensOfUser()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var email = TestHelpers.UniqueEmail("reset");
        var rotatedMobileToken = await RegisterAndMobileLoginAsync(client, email);
        // Döndürülmüş (tolerans penceresindeki) eski token da şifre sıfırlamadan sonra reddedilmeli.
        var mobileToken = await ReadMobileRefreshTokenAsync(await RefreshMobileAsync(client, rotatedMobileToken));
        var webCookie = GetCookieValue(await LoginAsync(client, email));

        string resetToken;
        using (var scope = factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = await userManager.FindByEmailAsync(email);
            resetToken = await userManager.GeneratePasswordResetTokenAsync(user!);
        }

        var reset = await client.PostAsJsonAsync("/api/auth/reset-password", new
        {
            email,
            token = resetToken,
            newPassword = "NewPassw0rd456"
        });
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);

        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, rotatedMobileToken));
        await AssertSessionExpiredAsync(await RefreshMobileAsync(client, mobileToken));
        await AssertSessionExpiredAsync(await RefreshWithCookieAsync(client, webCookie));
    }

    // ── me ──────────────────────────────────────────────────

    [Fact]
    public async Task Me_WithoutToken_Returns401_WithToken_ReturnsProfile()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);
        var email = TestHelpers.UniqueEmail("me");
        var accessToken = await TestHelpers.RegisterAsync(client, email);

        Assert.Equal(HttpStatusCode.Unauthorized, (await GetMeAsync(client, null)).StatusCode);

        var me = await GetMeAsync(client, accessToken);
        Assert.Equal(HttpStatusCode.OK, me.StatusCode);
        var body = await ReadJsonAsync(me);
        Assert.Equal(email, body.GetProperty("email").GetString());
        Assert.Equal("Test User", body.GetProperty("fullName").GetString());
    }

    // ── Rate limiting ───────────────────────────────────────

    [Fact]
    public async Task SessionEndpoints_UseOwnQuota_Of60PerMinute()
    {
        using var factory = new ChronicApiFactory();
        var client = CreateClient(factory);

        // 60 refresh "auth" kotasını (10) tüketmez ve kendi kotasına sığar.
        for (var i = 0; i < 60; i++)
            Assert.Equal(HttpStatusCode.Unauthorized, (await client.SendAsync(Post("/api/auth/refresh"))).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await client.SendAsync(Post("/api/auth/refresh"))).StatusCode);

        // Giriş hâlâ kendi kotasında.
        var login = await LoginAsync(client, TestHelpers.UniqueEmail("nobody"));
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }
}
