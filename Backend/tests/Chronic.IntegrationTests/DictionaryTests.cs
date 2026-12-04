using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Chronic.Domain.Entities;
using Chronic.Persistence.Contexts;
using Microsoft.Extensions.DependencyInjection;

namespace Chronic.IntegrationTests;

/// <summary>
/// Kullanıcı başına sözlük: herkes yalnızca kendi terimlerini ve sahipsiz ortak terimleri görür;
/// başkasının terimini ve ortak terimleri değiştiremez/silemez (404).
/// </summary>
public class DictionaryTests : IClassFixture<OwnershipFixture>
{
    private readonly OwnershipFixture _fx;

    public DictionaryTests(OwnershipFixture fixture) => _fx = fixture;

    private HttpClient A => _fx.UserA;
    private HttpClient B => _fx.UserB;

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
        => await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);

    private async Task<Guid> SeedSharedTermAsync(string term)
    {
        using var scope = _fx.Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var entity = new DictionaryTerm { Term = term, Definition = "ortak tanım", Category = "Genel", UserId = null };
        db.DictionaryTerms.Add(entity);
        await db.SaveChangesAsync();
        return entity.Id;
    }

    [Fact]
    public async Task Create_ReturnsCreatedOwnTerm()
    {
        var create = await A.PostAsJsonAsync("/api/dictionary", new { term = "  CQRS  ", definition = "Command Query Responsibility Segregation", category = "Mimari" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var body = await ReadJsonAsync(create);
        Assert.Equal("CQRS", body.GetProperty("term").GetString());
        Assert.False(body.GetProperty("isShared").GetBoolean());
    }

    [Fact]
    public async Task Create_WithoutCategory_IsAllowed()
    {
        var create = await A.PostAsJsonAsync("/api/dictionary", new { term = "DI", definition = "Dependency Injection" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        Assert.Equal("", (await ReadJsonAsync(create)).GetProperty("category").GetString());
    }

    [Theory]
    [InlineData("", "tanım")]
    [InlineData("terim", "")]
    public async Task Create_RejectsMissingFields(string term, string definition)
    {
        var create = await A.PostAsJsonAsync("/api/dictionary", new { term, definition, category = "x" });
        Assert.Equal(HttpStatusCode.BadRequest, create.StatusCode);
    }

    [Fact]
    public async Task OtherUserCannotSeeUpdateOrDelete()
    {
        var create = await A.PostAsJsonAsync("/api/dictionary", new { term = "A-terim", definition = "gizli", category = "Özel" });
        var id = await TestHelpers.ReadIdAsync(create);

        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await B.GetAsync("/api/dictionary")));

        var put = await B.PutAsJsonAsync($"/api/dictionary/{id}", new { term = "hacked", definition = "hacked", category = "x" });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);

        var delete = await B.DeleteAsync($"/api/dictionary/{id}");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);

        // A'nın terimi değişmeden duruyor.
        var list = await ReadJsonAsync(await A.GetAsync("/api/dictionary"));
        var own = list.EnumerateArray().Single(t => t.GetProperty("id").GetGuid() == id);
        Assert.Equal("A-terim", own.GetProperty("term").GetString());
    }

    [Fact]
    public async Task OwnerCanUpdateAndDelete()
    {
        var id = await TestHelpers.ReadIdAsync(await A.PostAsJsonAsync("/api/dictionary", new { term = "Eski", definition = "tanım", category = "Genel" }));

        var put = await A.PutAsJsonAsync($"/api/dictionary/{id}", new { term = "Yeni", definition = "yeni tanım", category = "Mimari" });
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("Yeni", (await ReadJsonAsync(put)).GetProperty("term").GetString());

        var delete = await A.DeleteAsync($"/api/dictionary/{id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await A.GetAsync("/api/dictionary")));

        // İkinci silme: artık yok.
        Assert.Equal(HttpStatusCode.NotFound, (await A.DeleteAsync($"/api/dictionary/{id}")).StatusCode);
    }

    [Fact]
    public async Task SharedTerm_IsVisibleToEveryone_ButReadOnly()
    {
        var id = await SeedSharedTermAsync($"Ortak-{Guid.NewGuid():N}");

        foreach (var client in new[] { A, B })
        {
            var list = await ReadJsonAsync(await client.GetAsync("/api/dictionary"));
            var shared = list.EnumerateArray().Single(t => t.GetProperty("id").GetGuid() == id);
            Assert.True(shared.GetProperty("isShared").GetBoolean());

            var put = await client.PutAsJsonAsync($"/api/dictionary/{id}", new { term = "hacked", definition = "hacked", category = "x" });
            Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync($"/api/dictionary/{id}")).StatusCode);
        }
    }

    [Fact]
    public async Task WithoutToken_Returns401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await _fx.Anonymous.GetAsync("/api/dictionary")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await _fx.Anonymous.DeleteAsync($"/api/dictionary/{Guid.NewGuid()}")).StatusCode);
    }
}
