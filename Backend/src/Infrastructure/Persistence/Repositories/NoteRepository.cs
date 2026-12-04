using System.Buffers.Text;
using System.Security.Cryptography;
using Chronic.Application.DTOs.Notes;
using Chronic.Application.Interfaces.Notes;
using Chronic.Domain.Entities;
using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly ApplicationDbContext _context;

    public NoteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static NoteDto ToDto(Note n) =>
        new(n.Id, n.Title, n.Content, n.ParentId, n.CreatedAt, n.UpdatedAt, n.IsPinned, n.Tags, n.Category, n.ShareToken);

    public async Task<List<NoteDto>> GetAllByUserAsync(string userId, CancellationToken ct = default)
    {
        return await _context.Notes
            .Where(n => n.UserId == userId && !n.IsDeleted)
            .OrderByDescending(n => n.IsPinned)
            .ThenByDescending(n => n.CreatedAt)
            .Select(n => new NoteDto(n.Id, n.Title, n.Content, n.ParentId, n.CreatedAt, n.UpdatedAt, n.IsPinned, n.Tags, n.Category, n.ShareToken))
            .ToListAsync(ct);
    }

    public async Task<NoteDto> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Not bulunamadı: {id}");
        return ToDto(note);
    }

    public async Task<NoteDto> CreateAsync(string title, string content, Guid? parentId, string userId, string tags = "", string category = "", CancellationToken ct = default)
    {
        var note = new Note { Title = title, Content = content, ParentId = parentId, UserId = userId, Tags = tags, Category = category };
        _context.Notes.Add(note);
        await _context.SaveChangesAsync(ct);
        return ToDto(note);
    }

    public async Task<NoteDto> UpdateAsync(Guid id, string title, string content, string userId, string tags = "", string category = "", CancellationToken ct = default)
    {
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Not bulunamadı: {id}");

        note.Title = title;
        note.Content = content;
        note.Tags = tags;
        note.Category = category;
        note.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        return ToDto(note);
    }

    public async Task<NoteDto> SetSharingAsync(Guid id, string userId, bool shared, CancellationToken ct = default)
    {
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Not bulunamadı: {id}");

        if (shared && note.ShareToken is null)
        {
            // 24 rastgele bayt → 32 karakter base64url: tahmin edilemez, URL'de kaçış gerektirmez.
            note.ShareToken = Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(24));
            note.SharedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);
        }
        else if (!shared && note.ShareToken is not null)
        {
            note.ShareToken = null;
            note.SharedAt = null;
            await _context.SaveChangesAsync(ct);
        }

        return ToDto(note);
    }

    public async Task<SharedNoteDto?> GetSharedAsync(string token, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > 64) return null;

        return await _context.Notes.AsNoTracking()
            .Where(n => n.ShareToken == token && !n.IsDeleted)
            .Select(n => new SharedNoteDto(n.Title, n.Content, n.Category, n.UpdatedAt ?? n.CreatedAt))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<NoteDto> TogglePinAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Not bulunamadı: {id}");

        note.IsPinned = !note.IsPinned;
        note.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);

        return ToDto(note);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Not bulunamadı: {id}");

        note.IsDeleted = true;
        note.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
    }
}
