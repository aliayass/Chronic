using Chronic.Application.DTOs.Dictionary;
using Chronic.Application.Interfaces.Dictionary;
using Chronic.Domain.Entities;
using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Repositories;

public class DictionaryRepository : IDictionaryRepository
{
    private readonly ApplicationDbContext _context;
    public DictionaryRepository(ApplicationDbContext context) => _context = context;

    public async Task<List<DictionaryTermDto>> GetAllAsync(string userId, CancellationToken ct = default)
    {
        return await _context.DictionaryTerms
            .Where(t => !t.IsDeleted && (t.UserId == userId || t.UserId == null))
            .OrderBy(t => t.Term)
            .Select(t => new DictionaryTermDto(t.Id, t.Term, t.Definition, t.Category, t.CreatedAt, t.UserId == null))
            .ToListAsync(ct);
    }

    public async Task<DictionaryTermDto> CreateAsync(string userId, string term, string definition, string category, CancellationToken ct = default)
    {
        var entity = new DictionaryTerm { Term = term, Definition = definition, Category = category, UserId = userId };
        _context.DictionaryTerms.Add(entity);
        await _context.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<DictionaryTermDto?> UpdateAsync(Guid id, string userId, string term, string definition, string category, CancellationToken ct = default)
    {
        var entity = await FindOwnedAsync(id, userId, ct);
        if (entity is null) return null;

        entity.Term = term;
        entity.Definition = definition;
        entity.Category = category;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
        return ToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var entity = await FindOwnedAsync(id, userId, ct);
        if (entity is null) return false;

        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
        return true;
    }

    // Ortak terimler (UserId == null) eşleşmez: kimse değiştiremez.
    private Task<DictionaryTerm?> FindOwnedAsync(Guid id, string userId, CancellationToken ct)
        => _context.DictionaryTerms.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId && !t.IsDeleted, ct);

    private static DictionaryTermDto ToDto(DictionaryTerm t)
        => new(t.Id, t.Term, t.Definition, t.Category, t.CreatedAt, t.UserId == null);
}
