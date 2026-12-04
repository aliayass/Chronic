using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Chronic.IntegrationTests;

/// <summary>
/// Hesap ayarları: profil güncelleme, şifre değiştirme (oturumlar kapanır), veri dışa aktarma
/// ve hesabın tüm verisiyle kalıcı silinmesi. Her test kendi API örneğini kullanır (auth rate limit'i ayrı).
/// </summary>
public class AccountTests
{
    private static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
        => await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);

    private static async Task<(ChronicApiFactory Factory, HttpClient Client, string Email)> SignUpAsync()
    {
        var factory = new ChronicApiFactory();
        var email = TestHelpers.UniqueEmail("account");
        var token = await TestHelpers.RegisterAsync(factory.CreateClient(), email);
        return (factory, TestHelpers.CreateAuthorizedClient(factory, token), email);
    }

    [Fact]
    public async Task Profile_GetAndUpdate()
    {
        var (factory, client, email) = await SignUpAsync();
        using var _ = factory;

        var profile = await JsonAsync(await client.GetAsync("/api/account"));
        Assert.Equal(email, profile.GetProperty("email").GetString());
        Assert.Equal("Test", profile.GetProperty("firstName").GetString());

        var update = await client.PutAsJsonAsync("/api/account", new { firstName = "  Ada ", lastName = "Lovelace" });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal("Ada", (await JsonAsync(update)).GetProperty("firstName").GetString());

        var me = await JsonAsync(await client.GetAsync("/api/auth/me"));
        Assert.Equal("Ada Lovelace", me.GetProperty("fullName").GetString());

        var invalid = await client.PutAsJsonAsync("/api/account", new { firstName = "", lastName = "X" });
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_RequiresCurrentPassword_AndRevokesOtherSessions()
    {
        var (factory, client, email) = await SignUpAsync();
        using var _ = factory;
        const string newPassword = "N3wPassword99";

        // İkinci cihaz: ayrı bir oturum (çerezli istemci).
        var otherDevice = factory.CreateClient();
        Assert.Equal(HttpStatusCode.OK, (await TestHelpers.LoginAsync(otherDevice, email, TestHelpers.ValidPassword)).StatusCode);

        var wrong = await client.PostAsJsonAsync("/api/auth/change-password",
            new { currentPassword = "Yanlis1234", newPassword });
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal("Mevcut şifre hatalı.", await TestHelpers.ReadStringAsync(wrong, "detail"));

        var weak = await client.PostAsJsonAsync("/api/auth/change-password",
            new { currentPassword = TestHelpers.ValidPassword, newPassword = "sadecekucuk" });
        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
        Assert.Contains("büyük harf", await TestHelpers.ReadStringAsync(weak, "detail"));

        var ok = await client.PostAsJsonAsync("/api/auth/change-password",
            new { currentPassword = TestHelpers.ValidPassword, newPassword });
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.False(string.IsNullOrWhiteSpace(await TestHelpers.ReadStringAsync(ok, "accessToken")));
        Assert.Contains(ok.Headers.GetValues("Set-Cookie"), c => c.StartsWith("chronic_rt="));

        // Diğer cihazın refresh token'ı iptal edildi.
        Assert.Equal(HttpStatusCode.Unauthorized, (await otherDevice.PostAsync("/api/auth/refresh", null)).StatusCode);

        var anon = factory.CreateClient();
        Assert.Equal(HttpStatusCode.Unauthorized, (await TestHelpers.LoginAsync(anon, email, TestHelpers.ValidPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await TestHelpers.LoginAsync(anon, email, newPassword)).StatusCode);
    }

    [Fact]
    public async Task Export_ContainsOnlyOwnLiveData()
    {
        var (factory, client, _) = await SignUpAsync();
        using var __ = factory;
        var other = TestHelpers.CreateAuthorizedClient(factory,
            await TestHelpers.RegisterAsync(factory.CreateClient(), TestHelpers.UniqueEmail("other")));

        await client.PostAsJsonAsync("/api/notes", new { title = "Benim notum", content = "içerik" });
        var deletedNote = await TestHelpers.ReadIdAsync(await client.PostAsJsonAsync("/api/notes", new { title = "Silinecek", content = "x" }));
        await client.DeleteAsync($"/api/notes/{deletedNote}");
        await client.PostAsJsonAsync("/api/tasks", new { title = "Kutudaki görev" });
        await client.PostAsJsonAsync("/api/journals", new { title = "Gün", content = "iyi", mood = "Happy" });
        await other.PostAsJsonAsync("/api/notes", new { title = "Başkasının notu", content = "gizli" });

        var response = await client.GetAsync("/api/account/export");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var export = await JsonAsync(response);

        var notes = export.GetProperty("notes").EnumerateArray().Select(n => n.GetProperty("title").GetString()).ToList();
        Assert.Equal(["Benim notum"], notes);
        Assert.Single(export.GetProperty("tasks").EnumerateArray());
        Assert.Single(export.GetProperty("journals").EnumerateArray());
        Assert.Equal("Test", export.GetProperty("profile").GetProperty("firstName").GetString());
    }

    [Fact]
    public async Task Delete_RequiresPassword_AndRemovesEverything()
    {
        var (factory, client, email) = await SignUpAsync();
        using var _ = factory;

        var projectResponse = await client.PostAsJsonAsync("/api/projects", new { name = "Proje", description = "" });
        var projectId = await TestHelpers.ReadIdAsync(projectResponse);
        await client.PostAsJsonAsync("/api/tasks", new { title = "Projede", projectId });
        var noteId = await TestHelpers.ReadIdAsync(await client.PostAsJsonAsync("/api/notes", new { title = "Not", content = "x" }));
        await client.DeleteAsync($"/api/notes/{noteId}"); // soft-delete edilmiş satır da silinmeli

        var wrong = new HttpRequestMessage(HttpMethod.Delete, "/api/account") { Content = JsonContent.Create(new { password = "Yanlis1234" }) };
        var wrongResponse = await client.SendAsync(wrong);
        Assert.Equal(HttpStatusCode.BadRequest, wrongResponse.StatusCode);
        Assert.Equal("Şifre hatalı.", await TestHelpers.ReadStringAsync(wrongResponse, "detail"));

        var delete = new HttpRequestMessage(HttpMethod.Delete, "/api/account") { Content = JsonContent.Create(new { password = TestHelpers.ValidPassword }) };
        Assert.Equal(HttpStatusCode.NoContent, (await client.SendAsync(delete)).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await TestHelpers.LoginAsync(factory.CreateClient(), email, TestHelpers.ValidPassword)).StatusCode);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.False(await db.Users.AnyAsync(u => u.Email == email));
        Assert.False(await db.Projects.AnyAsync(p => p.Id == projectId));
        Assert.False(await db.Tasks.AnyAsync(t => t.ProjectId == projectId));
        Assert.False(await db.Notes.AnyAsync(n => n.Id == noteId));
        Assert.Empty(await db.RefreshTokens.ToListAsync()); // bu API örneğindeki tek kullanıcıydı
    }

    [Fact]
    public async Task Register_WeakPassword_ReturnsTurkishIdentityErrors()
    {
        using var factory = new ChronicApiFactory();
        var response = await factory.CreateClient().PostAsJsonAsync("/api/auth/register", new
        {
            firstName = "A", lastName = "B", email = TestHelpers.UniqueEmail("weak"), password = "sadecekucuk"
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var detail = await TestHelpers.ReadStringAsync(response, "detail");
        Assert.Contains("rakam", detail);
        Assert.Contains("büyük harf", detail);
    }
}
