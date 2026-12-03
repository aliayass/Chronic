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

        var task = await repo.CreateAsync("Test yaz", "xUnit", project.Id, "High", due);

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
        await repo.CreateAsync("A", "", mine.Id);
        await repo.CreateAsync("B", "", theirs.Id);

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
        await repo.CreateAsync("A", "", project.Id);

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
        var task = await repo.CreateAsync("A", "", project.Id);

        var updated = await repo.UpdateStatusAsync(task.Id, "Done");

        Assert.Equal("Done", updated.Status);
        Assert.NotNull(updated.UpdatedAt);
    }

    [Fact]
    public async Task DeleteAsync_SoftDeletesTask()
    {
        await using var db = TestDbContextFactory.Create();
        var project = await AddProjectAsync(db, "alice", "P");
        var repo = new TaskRepository(db);
        var task = await repo.CreateAsync("A", "", project.Id);

        await repo.DeleteAsync(task.Id);

        Assert.Empty(await repo.GetByProjectAsync(project.Id));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.GetByIdAsync(task.Id));
    }

    [Fact]
    public async Task UpdateAsync_UnknownTask_Throws()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new TaskRepository(db);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => repo.UpdateAsync(Guid.NewGuid(), "x", "", "Todo"));
    }
}
