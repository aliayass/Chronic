using Chronic.Application.DTOs.Journals;
using Chronic.Application.Interfaces.Journals;
using Chronic.Domain.Entities;
using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Repositories;

public class JournalRepository : IJournalRepository
{
    private readonly ApplicationDbContext _context;

    public JournalRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<JournalDto>> GetAllByUserAsync(string userId, CancellationToken ct = default)
    {
        return await _context.Journals
            .Where(j => j.UserId == userId && !j.IsDeleted)
            .OrderByDescending(j => j.CreatedAt)
            .Select(j => new JournalDto(j.Id, j.Title, j.Content, j.Mood, j.Tags, j.CreatedAt))
            .ToListAsync(ct);
    }

    public async Task<JournalDto?> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
    {
        return await _context.Journals
            .Where(j => j.Id == id && j.UserId == userId && !j.IsDeleted)
            .Select(j => new JournalDto(j.Id, j.Title, j.Content, j.Mood, j.Tags, j.CreatedAt))
            .FirstOrDefaultAsync(ct);
    }

    public async Task<JournalDto> CreateAsync(string title, string content, string mood, string userId, string tags = "", CancellationToken ct = default)
    {
        var journal = new Journal
        {
            Title = title,
            Content = content,
            Mood = mood,
            UserId = userId,
            Tags = tags
        };

        _context.Journals.Add(journal);
        await _context.SaveChangesAsync(ct);

        return new JournalDto(journal.Id, journal.Title, journal.Content, journal.Mood, journal.Tags, journal.CreatedAt);
    }

    public async Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var journal = await _context.Journals
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId && !j.IsDeleted, ct);
        if (journal is null) return false;
        journal.IsDeleted = true;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    public async Task<JournalDto> UpdateAsync(Guid id, string title, string content, string mood, string userId, string tags = "", CancellationToken ct = default)
    {
        var journal = await _context.Journals
            .FirstOrDefaultAsync(j => j.Id == id && j.UserId == userId && !j.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Günlük girişi bulunamadı: {id}");

        journal.Title = title;
        journal.Content = content;
        journal.Mood = mood;
        journal.Tags = tags;
        journal.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return new JournalDto(journal.Id, journal.Title, journal.Content, journal.Mood, journal.Tags, journal.CreatedAt);
    }

}
