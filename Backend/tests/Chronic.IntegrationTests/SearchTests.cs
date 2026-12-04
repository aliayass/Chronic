using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Chronic.Application.Common;

namespace Chronic.IntegrationTests;

/// <summary>Global arama (GET /api/search) ve tek not okuma (GET /api/notes/{id}).</summary>
public class SearchTests : IClassFixture<OwnershipFixture>
{
    private readonly OwnershipFixture _fx;
    public SearchTests(OwnershipFixture fx) => _fx = fx;

    private HttpClient A => _fx.UserA;
    private HttpClient B => _fx.UserB;

    private static string TipTap(string text) => JsonSerializer.Serialize(new
    {
        type = "doc",
        content = new[] { new { type = "paragraph", content = new[] { new { type = "text", text } } } }
    });

    private static async Task<List<(string Type, string Title, string Snippet)>> SearchAsync(HttpClient client, string q)
    {
        var response = await client.GetAsync($"/api/search?q={Uri.EscapeDataString(q)}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);
        return body.EnumerateArray()
            .Select(e => (e.GetProperty("type").GetString()!, e.GetProperty("title").GetString()!, e.GetProperty("snippet").GetString()!))
            .ToList();
    }

    [Fact]
    public async Task FindsOwnContentAcrossTypes_CaseInsensitive()
    {
        var word = $"zebra{Guid.NewGuid():N}"[..12];
        await A.PostAsJsonAsync("/api/notes", new { title = "Altyapı notu", content = TipTap($"Bugün {word.ToUpperInvariant()} kümesini kurdum.") });
        await A.PostAsJsonAsync("/api/tasks", new { title = $"{word} görevi" });
        await A.PostAsJsonAsync("/api/journals", new { title = "Gün", content = TipTap($"{word} ile uğraştım"), mood = "Happy" });
        await A.PostAsJsonAsync("/api/projects", new { name = $"Proje {word}", description = "" });
        await A.PostAsJsonAsync("/api/dictionary", new { term = word, definition = "Test terimi", category = "" });
        await B.PostAsJsonAsync("/api/notes", new { title = $"B {word}", content = "gizli" });

        var results = await SearchAsync(A, word);

        Assert.Equal(["journal", "note", "project", "task", "term"], results.Select(r => r.Type).Order().ToArray());
        var note = results.Single(r => r.Type == "note");
        Assert.Equal("Altyapı notu", note.Title);
        Assert.Contains(word.ToUpperInvariant(), note.Snippet); // JSON değil düz metin
        Assert.DoesNotContain("paragraph", note.Snippet);
        Assert.DoesNotContain(results, r => r.Title.StartsWith("B "));
    }

    [Fact]
    public async Task DoesNotMatchTipTapJsonKeys()
    {
        await A.PostAsJsonAsync("/api/notes", new { title = "Sıradan", content = TipTap("içerik") });
        Assert.DoesNotContain(await SearchAsync(A, "paragraph"), r => r.Type == "note");
    }

    [Fact]
    public async Task RejectsTooShortQuery_WithTurkishMessage()
    {
        var response = await A.GetAsync("/api/search?q=a");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);
        Assert.Contains("Arama metni", body.GetProperty("errors").GetProperty("q")[0].GetString());
    }

    [Fact]
    public async Task GetNoteById_OwnerOnly()
    {
        var id = await TestHelpers.ReadIdAsync(await A.PostAsJsonAsync("/api/notes", new { title = "Tekil", content = "x" }));
        var own = await A.GetAsync($"/api/notes/{id}");
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Equal("Tekil", await TestHelpers.ReadStringAsync(own, "title"));
        Assert.Equal(HttpStatusCode.NotFound, (await B.GetAsync($"/api/notes/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await A.GetAsync($"/api/notes/{Guid.NewGuid()}")).StatusCode);
    }

    [Theory]
    [InlineData("""{"type":"doc","content":[{"type":"heading","content":[{"type":"text","text":"Başlık"}]},{"type":"paragraph","content":[{"type":"text","text":"gövde"}]}]}""", "Başlık gövde")]
    [InlineData("<p>Merhaba&nbsp;<b>dünya</b></p>", "Merhaba dünya")]
    [InlineData("düz   metin", "düz metin")]
    [InlineData("{bozuk json", "{bozuk json")]
    public void PlainText_ExtractsReadableText(string content, string expected)
        => Assert.Equal(expected, PlainText.From(content));

    [Fact]
    public void PlainText_SnippetCentersOnMatch()
    {
        var text = new string('a', 200) + " hedef " + new string('b', 200);
        var snippet = PlainText.Snippet(text, "HEDEF", 60);
        Assert.Contains("hedef", snippet);
        Assert.StartsWith("…", snippet);
        Assert.EndsWith("…", snippet);
    }
}
