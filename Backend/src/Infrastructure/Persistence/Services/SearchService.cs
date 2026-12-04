using Chronic.Application.Common;
using Chronic.Application.DTOs.Search;
using Chronic.Application.Interfaces.Search;
using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Services;

/// <summary>
/// Basit içerik araması. Veritabanında <c>lower(...) LIKE</c> ile aday satırlar bulunur; not ve günlük
/// içeriği TipTap JSON olduğundan ("paragraph", "type" gibi anahtarlar da eşleşir) eşleşme düz metin
/// üzerinde yeniden doğrulanır ve özet oradan üretilir.
/// </summary>
public class SearchService : ISearchService
{
    // Tür başına veritabanından çekilen en fazla aday (yanlış pozitifler elendikten sonra limit uygulanır).
    private const int CandidateLimit = 50;

    private readonly ApplicationDbContext _db;
    public SearchService(ApplicationDbContext db) => _db = db;

    public async Task<List<SearchResultDto>> SearchAsync(string userId, string query, int perTypeLimit, CancellationToken ct = default)
    {
        var q = query.ToLower();
        var results = new List<SearchResultDto>();

        var notes = await _db.Notes.AsNoTracking()
            .Where(n => n.UserId == userId && !n.IsDeleted
                && (n.Title.ToLower().Contains(q) || n.Content.ToLower().Contains(q) || n.Tags.ToLower().Contains(q)))
            .OrderByDescending(n => n.UpdatedAt ?? n.CreatedAt)
            .Take(CandidateLimit)
            .Select(n => new { n.Id, n.Title, n.Content, n.Tags, Updated = n.UpdatedAt ?? n.CreatedAt })
            .ToListAsync(ct);
        results.AddRange(notes
            .Select(n => (n, text: PlainText.From(n.Content)))
            .Where(x => Matches(query, x.n.Title, x.text, x.n.Tags))
            .Take(perTypeLimit)
            .Select(x => new SearchResultDto(SearchResultTypes.Note, x.n.Id, x.n.Title, PlainText.Snippet(x.text, query), x.n.Updated)));

        var tasks = await _db.Tasks.AsNoTracking()
            .Where(t => t.UserId == userId && !t.IsDeleted && (t.ProjectId == null || !t.Project!.IsDeleted)
                && (t.Title.ToLower().Contains(q) || t.Description.ToLower().Contains(q)))
            .OrderByDescending(t => t.UpdatedAt ?? t.CreatedAt)
            .Take(perTypeLimit)
            .Select(t => new { t.Id, t.Title, t.Description, t.ProjectId, Updated = t.UpdatedAt ?? t.CreatedAt })
            .ToListAsync(ct);
        results.AddRange(tasks.Select(t => new SearchResultDto(
            SearchResultTypes.Task, t.Id, t.Title, PlainText.Snippet(PlainText.From(t.Description), query), t.Updated, t.ProjectId)));

        var journals = await _db.Journals.AsNoTracking()
            .Where(j => j.UserId == userId && !j.IsDeleted
                && (j.Title.ToLower().Contains(q) || j.Content.ToLower().Contains(q) || j.Tags.ToLower().Contains(q)))
            .OrderByDescending(j => j.UpdatedAt ?? j.CreatedAt)
            .Take(CandidateLimit)
            .Select(j => new { j.Id, j.Title, j.Content, j.Tags, Updated = j.UpdatedAt ?? j.CreatedAt })
            .ToListAsync(ct);
        results.AddRange(journals
            .Select(j => (j, text: PlainText.From(j.Content)))
            .Where(x => Matches(query, x.j.Title, x.text, x.j.Tags))
            .Take(perTypeLimit)
            .Select(x => new SearchResultDto(SearchResultTypes.Journal, x.j.Id, x.j.Title, PlainText.Snippet(x.text, query), x.j.Updated)));

        var projects = await _db.Projects.AsNoTracking()
            .Where(p => p.UserId == userId && !p.IsDeleted
                && (p.Name.ToLower().Contains(q) || p.Description.ToLower().Contains(q)))
            .OrderByDescending(p => p.UpdatedAt ?? p.CreatedAt)
            .Take(perTypeLimit)
            .Select(p => new { p.Id, p.Name, p.Description, Updated = p.UpdatedAt ?? p.CreatedAt })
            .ToListAsync(ct);
        results.AddRange(projects.Select(p => new SearchResultDto(
            SearchResultTypes.Project, p.Id, p.Name, PlainText.Snippet(p.Description, query), p.Updated)));

        // Sözlük: kullanıcının terimleri + ortak (sahipsiz) terimler — sözlük sayfasıyla aynı görünürlük.
        var terms = await _db.DictionaryTerms.AsNoTracking()
            .Where(t => (t.UserId == userId || t.UserId == null) && !t.IsDeleted
                && (t.Term.ToLower().Contains(q) || t.Definition.ToLower().Contains(q)))
            .OrderBy(t => t.Term)
            .Take(perTypeLimit)
            .Select(t => new { t.Id, t.Term, t.Definition, Updated = t.UpdatedAt ?? t.CreatedAt })
            .ToListAsync(ct);
        results.AddRange(terms.Select(t => new SearchResultDto(
            SearchResultTypes.Term, t.Id, t.Term, PlainText.Snippet(t.Definition, query), t.Updated)));

        return results;
    }

    private static bool Matches(string query, params string[] fields)
        => fields.Any(f => f.Contains(query, StringComparison.CurrentCultureIgnoreCase));
}
