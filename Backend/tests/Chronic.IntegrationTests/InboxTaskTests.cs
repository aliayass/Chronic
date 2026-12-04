using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chronic.IntegrationTests;

/// <summary>
/// Projesiz görevler ("Gelen kutusu"): proje olmadan görev oluşturma, projeye taşıma / geri alma,
/// sahiplik (başkasının görevine ya da projesine taşıma 404).
/// </summary>
public class InboxTaskTests : IClassFixture<OwnershipFixture>
{
    private readonly OwnershipFixture _fx;
    public InboxTaskTests(OwnershipFixture fx) => _fx = fx;

    private HttpClient A => _fx.UserA;
    private HttpClient B => _fx.UserB;

    private static async Task<JsonElement> JsonAsync(HttpResponseMessage response)
        => await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);

    private async Task<Guid> CreateProjectAsync(HttpClient client, string name)
    {
        var response = await client.PostAsJsonAsync("/api/projects", new { name, description = "" });
        return await TestHelpers.ReadIdAsync(response);
    }

    [Fact]
    public async Task CreateWithoutProject_GoesToInbox_AndIsListed()
    {
        var create = await A.PostAsJsonAsync("/api/tasks", new { title = "Projesiz görev" });
        Assert.Equal(HttpStatusCode.OK, create.StatusCode);
        var task = await JsonAsync(create);
        Assert.Equal(JsonValueKind.Null, task.GetProperty("projectId").ValueKind);
        Assert.Equal(JsonValueKind.Null, task.GetProperty("projectName").ValueKind);
        Assert.Equal("", task.GetProperty("description").GetString());

        var id = task.GetProperty("id").GetGuid();
        Assert.Contains(id, await TestHelpers.ReadIdsAsync(await A.GetAsync("/api/tasks")));
        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await B.GetAsync("/api/tasks")));

        // Gelen kutusundaki görev de normal görev gibi güncellenir / silinir.
        var status = await A.PatchAsJsonAsync($"/api/tasks/{id}/status", new { status = "Done" });
        Assert.Equal(HttpStatusCode.OK, status.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await B.DeleteAsync($"/api/tasks/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await A.DeleteAsync($"/api/tasks/{id}")).StatusCode);
    }

    [Fact]
    public async Task Move_BetweenInboxAndProject()
    {
        var projectId = await CreateProjectAsync(A, "Taşıma hedefi");
        var id = await TestHelpers.ReadIdAsync(await A.PostAsJsonAsync("/api/tasks", new { title = "Taşınacak" }));

        var toProject = await JsonAsync(await A.PatchAsJsonAsync($"/api/tasks/{id}/project", new { projectId }));
        Assert.Equal(projectId, toProject.GetProperty("projectId").GetGuid());
        Assert.Equal("Taşıma hedefi", toProject.GetProperty("projectName").GetString());
        Assert.Contains(id, await TestHelpers.ReadIdsAsync(await A.GetAsync($"/api/tasks/project/{projectId}")));

        var toInbox = await JsonAsync(await A.PatchAsJsonAsync($"/api/tasks/{id}/project", new { projectId = (Guid?)null }));
        Assert.Equal(JsonValueKind.Null, toInbox.GetProperty("projectId").ValueKind);
        Assert.DoesNotContain(id, await TestHelpers.ReadIdsAsync(await A.GetAsync($"/api/tasks/project/{projectId}")));
    }

    [Fact]
    public async Task Move_ToOthersProject_OrOthersTask_Returns404()
    {
        var foreignProject = await CreateProjectAsync(B, "B'nin projesi");
        var myTask = await TestHelpers.ReadIdAsync(await A.PostAsJsonAsync("/api/tasks", new { title = "Benim" }));
        var theirTask = await TestHelpers.ReadIdAsync(await B.PostAsJsonAsync("/api/tasks", new { title = "Onun" }));

        var intoForeign = await A.PatchAsJsonAsync($"/api/tasks/{myTask}/project", new { projectId = foreignProject });
        Assert.Equal(HttpStatusCode.NotFound, intoForeign.StatusCode);

        var stealing = await A.PatchAsJsonAsync($"/api/tasks/{theirTask}/project", new { projectId = (Guid?)null });
        Assert.Equal(HttpStatusCode.NotFound, stealing.StatusCode);
    }

    [Fact]
    public async Task DeletingProject_HidesItsTasks_ButNotInboxTasks()
    {
        var projectId = await CreateProjectAsync(A, "Silinecek proje");
        var inProject = await TestHelpers.ReadIdAsync(await A.PostAsJsonAsync("/api/tasks", new { title = "Projede", projectId }));
        var inInbox = await TestHelpers.ReadIdAsync(await A.PostAsJsonAsync("/api/tasks", new { title = "Kutuda" }));

        Assert.Equal(HttpStatusCode.NoContent, (await A.DeleteAsync($"/api/projects/{projectId}")).StatusCode);

        var ids = await TestHelpers.ReadIdsAsync(await A.GetAsync("/api/tasks"));
        Assert.DoesNotContain(inProject, ids);
        Assert.Contains(inInbox, ids);
    }
}
