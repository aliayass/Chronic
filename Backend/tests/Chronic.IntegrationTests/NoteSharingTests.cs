using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chronic.IntegrationTests;

/// <summary>Notu paylaş: herkese açık salt okunur bağlantı, iptal, sahiplik.</summary>
public class NoteSharingTests : IClassFixture<OwnershipFixture>
{
    private readonly OwnershipFixture _fx;
    public NoteSharingTests(OwnershipFixture fx) => _fx = fx;

    private HttpClient A => _fx.UserA;
    private HttpClient B => _fx.UserB;
    private HttpClient Anonymous => _fx.Anonymous;

    private async Task<Guid> CreateNoteAsync(string title)
        => await TestHelpers.ReadIdAsync(await A.PostAsJsonAsync("/api/notes", new { title, content = "paylaşılan içerik", category = "Backend" }));

    private async Task<string> ShareAsync(Guid id)
    {
        var response = await A.PostAsync($"/api/notes/{id}/share", null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var token = await TestHelpers.ReadStringAsync(response, "shareToken");
        Assert.False(string.IsNullOrWhiteSpace(token));
        return token!;
    }

    [Fact]
    public async Task Share_IsReadableAnonymously_WithoutOwnerData()
    {
        var id = await CreateNoteAsync("Herkese açık");
        var token = await ShareAsync(id);
        Assert.True(token.Length >= 32);
        Assert.Equal(token, await ShareAsync(id)); // idempotent: aynı bağlantı

        var response = await Anonymous.GetAsync($"/api/shared/{token}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("no-store", response.Headers.CacheControl?.ToString());
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);
        Assert.Equal("Herkese açık", body.GetProperty("title").GetString());
        Assert.Equal("paylaşılan içerik", body.GetProperty("content").GetString());
        Assert.False(body.TryGetProperty("userId", out _));
        Assert.False(body.TryGetProperty("id", out _));

        // Liste de paylaşım durumunu gösterir.
        var notes = await A.GetFromJsonAsync<JsonElement>("/api/notes", TestHelpers.Json);
        Assert.Contains(notes.EnumerateArray(), n => n.GetProperty("shareToken").GetString() == token);
    }

    [Fact]
    public async Task Unshare_RevokesLink_AndResharingIssuesNewToken()
    {
        var id = await CreateNoteAsync("Geçici paylaşım");
        var first = await ShareAsync(id);

        var unshare = await A.DeleteAsync($"/api/notes/{id}/share");
        Assert.Equal(HttpStatusCode.OK, unshare.StatusCode);
        Assert.Null(await TestHelpers.ReadStringAsync(unshare, "shareToken"));
        Assert.Equal(HttpStatusCode.NotFound, (await Anonymous.GetAsync($"/api/shared/{first}")).StatusCode);

        var second = await ShareAsync(id);
        Assert.NotEqual(first, second);
        Assert.Equal(HttpStatusCode.NotFound, (await Anonymous.GetAsync($"/api/shared/{first}")).StatusCode);
    }

    [Fact]
    public async Task OnlyOwnerCanShare_AndDeletedNotesDisappear()
    {
        var id = await CreateNoteAsync("Sahipli");
        Assert.Equal(HttpStatusCode.NotFound, (await B.PostAsync($"/api/notes/{id}/share", null)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await B.DeleteAsync($"/api/notes/{id}/share")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Anonymous.PostAsync($"/api/notes/{id}/share", null)).StatusCode);

        var token = await ShareAsync(id);
        Assert.Equal(HttpStatusCode.NoContent, (await A.DeleteAsync($"/api/notes/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Anonymous.GetAsync($"/api/shared/{token}")).StatusCode);
    }

    [Fact]
    public async Task UnknownToken_Returns404ProblemDetails()
    {
        var response = await Anonymous.GetAsync("/api/shared/yok-boyle-bir-anahtar");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("Bu bağlantı geçersiz ya da paylaşım kapatılmış.", await TestHelpers.ReadStringAsync(response, "detail"));
    }
}
