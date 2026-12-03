using Chronic.Persistence.Repositories;

namespace Chronic.Tests;

public class NoteRepositoryTests
{
    private const string Alice = "user-alice";
    private const string Bob = "user-bob";

    [Fact]
    public async Task CreateAsync_PersistsNoteForOwner()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new NoteRepository(db);

        var created = await repo.CreateAsync("Başlık", "İçerik", null, Alice, "a,b", "Kod");

        var fetched = await repo.GetByIdAsync(created.Id, Alice);
        Assert.Equal("Başlık", fetched.Title);
        Assert.Equal("İçerik", fetched.Content);
        Assert.Equal("a,b", fetched.Tags);
        Assert.Equal("Kod", fetched.Category);
        Assert.False(fetched.IsPinned);
    }

    [Fact]
    public async Task GetAllByUserAsync_ReturnsOnlyOwnNotes_PinnedFirst()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new NoteRepository(db);

        var first = await repo.CreateAsync("Eski", "", null, Alice);
        await repo.CreateAsync("Yeni", "", null, Alice);
        await repo.CreateAsync("Bob'un notu", "", null, Bob);
        await repo.TogglePinAsync(first.Id, Alice);

        var notes = await repo.GetAllByUserAsync(Alice);

        Assert.Equal(2, notes.Count);
        Assert.DoesNotContain(notes, n => n.Title == "Bob'un notu");
        Assert.Equal(first.Id, notes[0].Id);
        Assert.True(notes[0].IsPinned);
    }

    [Fact]
    public async Task TogglePinAsync_FlipsPinState()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new NoteRepository(db);
        var note = await repo.CreateAsync("Not", "", null, Alice);

        var pinned = await repo.TogglePinAsync(note.Id, Alice);
        var unpinned = await repo.TogglePinAsync(note.Id, Alice);

        Assert.True(pinned.IsPinned);
        Assert.False(unpinned.IsPinned);
        Assert.NotNull(unpinned.UpdatedAt);
    }

    [Fact]
    public async Task DeleteAsync_SoftDeletesAndHidesNote()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new NoteRepository(db);
        var note = await repo.CreateAsync("Silinecek", "", null, Alice);

        await repo.DeleteAsync(note.Id, Alice);

        Assert.Empty(await repo.GetAllByUserAsync(Alice));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.GetByIdAsync(note.Id, Alice));
        Assert.True(db.Notes.Single(n => n.Id == note.Id).IsDeleted);
    }

    [Fact]
    public async Task OtherUser_CannotReadUpdatePinOrDeleteNote()
    {
        await using var db = TestDbContextFactory.Create();
        var repo = new NoteRepository(db);
        var note = await repo.CreateAsync("Özel", "gizli", null, Alice);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.GetByIdAsync(note.Id, Bob));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.UpdateAsync(note.Id, "Ele geçti", "", Bob));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.TogglePinAsync(note.Id, Bob));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.DeleteAsync(note.Id, Bob));

        var unchanged = await repo.GetByIdAsync(note.Id, Alice);
        Assert.Equal("Özel", unchanged.Title);
    }
}
