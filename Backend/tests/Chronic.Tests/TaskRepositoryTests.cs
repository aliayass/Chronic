using Chronic.Domain.Entities;
using Chronic.Persistence.Contexts;
using Chronic.Persistence.Repositories;

namespace Chronic.Tests;

public class TaskRepositoryTests
{
    private static async Task<Project> AddProjectAsync(ApplicationDbContext db, string userId, string name)
    {
        var project = new Project { Name = name, UserId = userId };
        db.Projects.Add(project);
        await db.SaveChangesAsync();
        return project;
    }

    [Fact]
    public async Task CreateAsync_StartsAsTodoWithGivenPriority()
    {
        await using var db = TestDbContextFactory.Create();
        var project = await AddProjectAsync(db, "alice", "Chronic");
        var repo = new TaskRepository(db);
        var due = new DateTime(2027, 1, 15, 0, 0, 0, DateTimeKind.Utc);

        var task = await repo.CreateAsync("Test yaz", "xUnit", project.Id, "alice", "High", due);

        Assert.Equal("Todo", task.Status);
        Assert.Equal("High", task.Priority);
        Assert.Equal(due, task.DueDate);
        Assert.Equal(project.Id, task.ProjectId);
    }

    [Fact]
    public async Task GetAllByUserAsync_ReturnsTasksOfOwnProjectsWithProjectName()
    {
        await using var db = TestDbContextFactory.Create();
        var mine = await AddProjectAsync(db, "alice", "Benim");
        var theirs = await AddProjectAsync(db, "bob", "Onun");
        var repo = new TaskRepository(db);
        await repo.CreateAsync("A", "", mine.Id, "alice");
        await repo.CreateAsync("B", "", theirs.Id, "bob");

        var tasks = await repo.GetAllByUserAsync("alice");

        var task = Assert.Single(tasks);
        Assert.Equal("A", task.Title);
        Assert.Equal("Benim", task.ProjectName);
    }

    [Fact]
    public async Task GetAllByUserAsync_ExcludesTasksOfDeletedProjects()
    {
        await using var db = TestDbContextFactory.Create();
        var project = await AddProjectAsync(db, "alice", "Arşiv");
        var repo = new TaskRepository(db);
        await repo.CreateAsync("A", "", project.Id, "alice");

        project.IsDeleted = true;
        await db.SaveChangesAsync();

        Assert.Empty(await repo.GetAllByUserAsync("alice"));
    }

    [Fact]
    public async Task UpdateStatusAsync_ChangesStatusAndStampsUpdatedAt()
    {
        await using var db = TestDbContextFactory.Create();
        var project = await AddProjectAsync(db, "alice", "P");
        var repo = new TaskRepository(db);
        var task = await repo.CreateAsync("A", "", project.Id, "alice");

        var updated = await repo.UpdateStatusAsync(task.Id, "Done", "alice");

        Assert.Equal("Done", updated.Status);
        Assert.NotNull(updated.UpdatedAt);
    }

    [Fact]
    public async Task DeleteAsync_SoftDeletesTask()
    {
        await using var db = TestDbContextFactory.Create();
        var project = await AddProjectAsync(db, "alice", "P");
        var repo = new TaskRepository(db);
        var task = await repo.CreateAsync("A", "", project.Id, "alice");

        await repo.DeleteAsync(task.Id, "alice");

        Assert.Empty(await repo.GetByProjectAsync(project.Id, "alice"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.GetByIdAsync(task.Id, "alice"));
    }

    [Fact]
    public async Task UpdateAsync_UnknownTask_Throws()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new TaskRepository(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => repo.UpdateAsync(Guid.NewGuid(), "alice", "x", "", "Todo"));
    }

    // --- Sahiplik (IDOR) korumaları ---

    [Fact]
    public async Task CreateAsync_InOthersProject_Throws()
    {
        await using var db = TestDbContextFactory.Create();
        var theirs = await AddProjectAsync(db, "bob", "Onun");
        var repo = new TaskRepository(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => repo.CreateAsync("X", "", theirs.Id, "alice"));
    }

    [Fact]
    public async Task OthersTask_CannotBeReadUpdatedOrDeleted()
    {
        await using var db = TestDbContextFactory.Create();
        var theirs = await AddProjectAsync(db, "bob", "Onun");
        var repo = new TaskRepository(db);
        var task = await repo.CreateAsync("Gizli", "", theirs.Id, "bob");

        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.GetByIdAsync(task.Id, "alice"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.UpdateAsync(task.Id, "alice", "x", "", "Done"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.UpdateStatusAsync(task.Id, "Done", "alice"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.DeleteAsync(task.Id, "alice"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.GetByProjectAsync(theirs.Id, "alice"));

        var stillThere = await repo.GetByIdAsync(task.Id, "bob");
        Assert.Equal("Todo", stillThere.Status);
    }
}
