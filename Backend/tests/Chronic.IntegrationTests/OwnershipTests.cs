using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chronic.IntegrationTests;

/// <summary>
/// Kaynak sahipliği: A kullanıcısının oluşturduğu kaynağı B göremez, güncelleyemez, silemez.
/// API, başkasına ait kaynak için kaynağın varlığını sızdırmamak adına tutarlı olarak 404 döner.
/// Her testin sonunda A'nın kaynağının değişmeden durduğu da doğrulanır.
/// </summary>
public class OwnershipTests : IClassFixture<OwnershipFixture>
{
    private readonly OwnershipFixture _fx;

    public OwnershipTests(OwnershipFixture fixture) => _fx = fixture;

    private HttpClient A => _fx.UserA;
    private HttpClient B => _fx.UserB;

    private static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
        => await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);

    // ── Notes ───────────────────────────────────────────────

    [Fact]
    public async Task Notes_OtherUserCannotReadUpdatePinOrDelete()
    {
        var create = await A.PostAsJsonAsync("/api/notes", new { title = "A note", content = "secret", parentId = (Guid?)null });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var id = await TestHelpers.ReadIdAsync(create);

        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await B.GetAsync("/api/notes")));

        var put = await B.PutAsJsonAsync($"/api/notes/{id}", new { id, title = "hacked", content = "hacked" });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);

        var pin = await B.PatchAsync($"/api/notes/{id}/pin", null);
        Assert.Equal(HttpStatusCode.NotFound, pin.StatusCode);

        var delete = await B.DeleteAsync($"/api/notes/{id}");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);

        var ownerList = await ReadJsonAsync(await A.GetAsync("/api/notes"));
        var note = ownerList.EnumerateArray().Single(n => n.GetProperty("id").GetGuid() == id);
        Assert.Equal("A note", note.GetProperty("title").GetString());
        Assert.False(note.GetProperty("isPinned").GetBoolean());
    }

    // ── Projects ────────────────────────────────────────────

    [Fact]
    public async Task Projects_OtherUserCannotReadUpdateDeleteOrAddTasks()
    {
        var create = await A.PostAsJsonAsync("/api/projects", new { name = "A project", description = "desc" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var id = await TestHelpers.ReadIdAsync(create);

        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await B.GetAsync("/api/projects")));

        var tasksOfProject = await B.GetAsync($"/api/tasks/project/{id}");
        Assert.Equal(HttpStatusCode.NotFound, tasksOfProject.StatusCode);

        var addTask = await B.PostAsJsonAsync("/api/tasks", new { title = "injected", description = "x", projectId = id });
        Assert.Equal(HttpStatusCode.NotFound, addTask.StatusCode);

        var put = await B.PutAsJsonAsync($"/api/projects/{id}", new { name = "hacked", description = "hacked" });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);

        var delete = await B.DeleteAsync($"/api/projects/{id}");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);

        var ownerList = await ReadJsonAsync(await A.GetAsync("/api/projects"));
        var project = ownerList.EnumerateArray().Single(p => p.GetProperty("id").GetGuid() == id);
        Assert.Equal("A project", project.GetProperty("name").GetString());
        var ownerTasks = await TestHelpers.ReadIdsAsync(await A.GetAsync($"/api/tasks/project/{id}"));
        Assert.Empty(ownerTasks);
    }

    // ── Tasks ───────────────────────────────────────────────

    [Fact]
    public async Task Tasks_OtherUserCannotReadUpdateToggleOrDelete()
    {
        var project = await A.PostAsJsonAsync("/api/projects", new { name = "Task host", description = "" });
        Assert.Equal(HttpStatusCode.Created, project.StatusCode);
        var projectId = await TestHelpers.ReadIdAsync(project);

        var create = await A.PostAsJsonAsync("/api/tasks", new { title = "A task", description = "d", projectId });
        Assert.Equal(HttpStatusCode.OK, create.StatusCode);
        var id = await TestHelpers.ReadIdAsync(create);

        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await B.GetAsync("/api/tasks")));

        var put = await B.PutAsJsonAsync($"/api/tasks/{id}", new { title = "hacked", description = "hacked", status = "Done" });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);

        var status = await B.PatchAsJsonAsync($"/api/tasks/{id}/status", new { status = "Done" });
        Assert.Equal(HttpStatusCode.NotFound, status.StatusCode);

        var toggle = await B.PatchAsync($"/api/tasks/{id}/toggle", null);
        Assert.Equal(HttpStatusCode.NotFound, toggle.StatusCode);

        var delete = await B.DeleteAsync($"/api/tasks/{id}");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);

        var ownerTasks = await ReadJsonAsync(await A.GetAsync("/api/tasks"));
        var task = ownerTasks.EnumerateArray().Single(t => t.GetProperty("id").GetGuid() == id);
        Assert.Equal("A task", task.GetProperty("title").GetString());
        Assert.Equal("Todo", task.GetProperty("status").GetString());
    }

    // ── Journals ────────────────────────────────────────────

    [Fact]
    public async Task Journals_OtherUserCannotReadUpdateOrDelete()
    {
        var create = await A.PostAsJsonAsync("/api/journals", new { title = "Dear diary", content = "private", mood = "Happy", tags = "" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var id = await TestHelpers.ReadIdAsync(create);

        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await B.GetAsync("/api/journals")));

        var get = await B.GetAsync($"/api/journals/{id}");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        var put = await B.PutAsJsonAsync($"/api/journals/{id}", new { title = "hacked", content = "hacked", mood = "Sad", tags = "" });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);

        var delete = await B.DeleteAsync($"/api/journals/{id}");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);

        var owner = await A.GetAsync($"/api/journals/{id}");
        Assert.Equal(HttpStatusCode.OK, owner.StatusCode);
        Assert.Equal("Dear diary", (await ReadJsonAsync(owner)).GetProperty("title").GetString());
    }

    // ── Blog ────────────────────────────────────────────────

    [Fact]
    public async Task Blog_OtherUserCannotReadDraftUpdatePublishOrDelete()
    {
        var create = await A.PostAsJsonAsync("/api/blog", new { title = "Draft post", content = "draft body" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var id = await TestHelpers.ReadIdAsync(create);

        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await B.GetAsync("/api/blog/mine")));

        var get = await B.GetAsync($"/api/blog/mine/{id}");
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        var put = await B.PutAsJsonAsync($"/api/blog/{id}", new { title = "hacked", content = "hacked" });
        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);

        var publish = await B.PatchAsJsonAsync($"/api/blog/{id}/publish", new { isPublished = true });
        Assert.Equal(HttpStatusCode.NotFound, publish.StatusCode);

        var delete = await B.DeleteAsync($"/api/blog/{id}");
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);

        // Taslak, herkese açık listede de görünmez.
        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await _fx.Anonymous.GetAsync("/api/blog")));

        var owner = await A.GetAsync($"/api/blog/mine/{id}");
        Assert.Equal(HttpStatusCode.OK, owner.StatusCode);
        var post = await ReadJsonAsync(owner);
        Assert.Equal("Draft post", post.GetProperty("title").GetString());
        Assert.False(post.GetProperty("isPublished").GetBoolean());
    }

    // ── Kimliksiz erişim ────────────────────────────────────

    public static TheoryData<string, string> ProtectedEndpoints => new()
    {
        { "GET", "/api/notes" },
        { "POST", "/api/notes" },
        { "PUT", $"/api/notes/{Guid.Empty}" },
        { "DELETE", $"/api/notes/{Guid.Empty}" },
        { "GET", "/api/projects" },
        { "POST", "/api/projects" },
        { "PUT", $"/api/projects/{Guid.Empty}" },
        { "DELETE", $"/api/projects/{Guid.Empty}" },
        { "GET", "/api/tasks" },
        { "POST", "/api/tasks" },
        { "PUT", $"/api/tasks/{Guid.Empty}" },
        { "DELETE", $"/api/tasks/{Guid.Empty}" },
        { "GET", "/api/journals" },
        { "GET", $"/api/journals/{Guid.Empty}" },
        { "POST", "/api/journals" },
        { "PUT", $"/api/journals/{Guid.Empty}" },
        { "DELETE", $"/api/journals/{Guid.Empty}" },
        { "GET", "/api/blog/mine" },
        { "GET", $"/api/blog/mine/{Guid.Empty}" },
        { "POST", "/api/blog" },
        { "PUT", $"/api/blog/{Guid.Empty}" },
        { "DELETE", $"/api/blog/{Guid.Empty}" },
        { "GET", "/api/dashboard/summary" },
        { "POST", "/api/ai/chat" },
    };

    [Theory]
    [MemberData(nameof(ProtectedEndpoints))]
    public async Task ProtectedEndpoints_WithoutToken_Return401(string method, string url)
    {
        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method is "POST" or "PUT")
            request.Content = JsonContent.Create(new { });

        var response = await _fx.Anonymous.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Blog_PublishedListIsPublic()
    {
        var response = await _fx.Anonymous.GetAsync("/api/blog");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
