using Chronic.Persistence.Repositories;

namespace Chronic.Tests;

public class JournalRepositoryTests
{
    [Fact]
    public async Task CreateAndGetById_RoundTripsTags()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new JournalRepository(db);

        var created = await repo.CreateAsync("Gün", "{}", "iyi", "alice", "dotnet, ef");
        var fetched = await repo.GetByIdAsync(created.Id, "alice");

        Assert.NotNull(fetched);
        Assert.Equal("dotnet, ef", fetched!.Tags);
    }

    [Fact]
    public async Task UpdateAsync_ChangesFieldsAndTags()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new JournalRepository(db);
        var entry = await repo.CreateAsync("Eski", "a", "normal", "alice");

        var updated = await repo.UpdateAsync(entry.Id, "Yeni", "b", "harika", "alice", "react");

        Assert.Equal("Yeni", updated.Title);
        Assert.Equal("harika", updated.Mood);
        Assert.Equal("react", updated.Tags);
    }

    [Fact]
    public async Task DeleteAsync_SoftDeletesAndHidesEntry()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new JournalRepository(db);
        var entry = await repo.CreateAsync("Sil", "x", "iyi", "alice");

        Assert.True(await repo.DeleteAsync(entry.Id, "alice"));
        Assert.Null(await repo.GetByIdAsync(entry.Id, "alice"));
        Assert.Empty(await repo.GetAllByUserAsync("alice"));
        Assert.False(await repo.DeleteAsync(entry.Id, "alice"));
    }

    // --- Sahiplik (IDOR) korumaları ---

    [Fact]
    public async Task OthersEntry_CannotBeReadUpdatedOrDeleted()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new JournalRepository(db);
        var entry = await repo.CreateAsync("Gizli", "x", "iyi", "bob");

        Assert.Null(await repo.GetByIdAsync(entry.Id, "alice"));
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => repo.UpdateAsync(entry.Id, "x", "y", "kötü", "alice"));
        Assert.False(await repo.DeleteAsync(entry.Id, "alice"));
        Assert.Empty(await repo.GetAllByUserAsync("alice"));

        var stillThere = await repo.GetByIdAsync(entry.Id, "bob");
        Assert.Equal("Gizli", stillThere!.Title);
    }
}
