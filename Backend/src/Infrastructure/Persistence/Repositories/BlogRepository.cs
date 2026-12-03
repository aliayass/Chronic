using Chronic.Application.Common;
using Chronic.Application.DTOs.Blog;
using Chronic.Application.Interfaces.Blog;
using Chronic.Domain.Entities;
using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Repositories;

public class BlogRepository : IBlogRepository
{
    private readonly ApplicationDbContext _context;
    public BlogRepository(ApplicationDbContext context) => _context = context;

    private IQueryable<BlogPost> Active => _context.BlogPosts.Where(b => !b.IsDeleted);

    // ── Okuma ───────────────────────────────────────────────

    public async Task<List<BlogPostListItemDto>> GetPublishedAsync(CancellationToken ct = default)
    {
        return await (
            from b in Active.Where(b => b.IsPublished)
            join u in _context.Users on b.UserId equals u.Id into users
            from u in users.DefaultIfEmpty()
            orderby b.PublishedAt descending
            select new BlogPostListItemDto(
                b.Id, b.Title, b.Slug, b.Summary, b.Tags, b.CoverImageUrl, b.IsPublished, b.PublishedAt,
                b.ViewCount, u == null ? "" : (u.FirstName + " " + u.LastName).Trim(), b.CreatedAt, b.UpdatedAt)
        ).ToListAsync(ct);
    }

    public async Task<BlogPostDto?> GetPublishedBySlugAsync(string slug, bool incrementViews, CancellationToken ct = default)
    {
        var normalized = (slug ?? string.Empty).Trim().ToLowerInvariant();
        if (normalized.Length == 0) return null;

        var post = await Active.FirstOrDefaultAsync(b => b.IsPublished && b.Slug == normalized, ct);
        if (post is null) return null;

        if (incrementViews)
        {
            // Atomik artış — eşzamanlı okumalarda sayaç kaybolmasın.
            await _context.BlogPosts
                .Where(b => b.Id == post.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.ViewCount, b => b.ViewCount + 1), ct);
            post.ViewCount += 1;
        }

        return await ToDtoAsync(post, ct);
    }

    public async Task<List<BlogPostListItemDto>> GetAllByUserAsync(string userId, CancellationToken ct = default)
    {
        var authorName = await GetAuthorNameAsync(userId, ct);
        var posts = await Active
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.UpdatedAt ?? b.CreatedAt)
            .ToListAsync(ct);

        return posts.Select(b => new BlogPostListItemDto(
            b.Id, b.Title, b.Slug, b.Summary, b.Tags, b.CoverImageUrl, b.IsPublished, b.PublishedAt,
            b.ViewCount, authorName, b.CreatedAt, b.UpdatedAt)).ToList();
    }

    public async Task<BlogPostDto> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
        => await ToDtoAsync(await FindOwnedAsync(id, userId, ct), ct);

    public Task<int> GetTotalViewsByUserAsync(string userId, CancellationToken ct = default)
        => Active.Where(b => b.UserId == userId).SumAsync(b => b.ViewCount, ct);

    // ── Yazma ───────────────────────────────────────────────

    public async Task<BlogPostDto> CreateAsync(string userId, string title, string content, string summary, string tags,
        string? slug, string? coverImageUrl, bool isPublished, CancellationToken ct = default)
    {
        var entity = new BlogPost
        {
            UserId = userId,
            Title = title,
            Content = content,
            Summary = summary,
            Tags = tags,
            CoverImageUrl = coverImageUrl,
            IsPublished = isPublished,
            PublishedAt = isPublished ? DateTime.UtcNow : null,
        };
        entity.Slug = await ResolveSlugAsync(slug, title, entity.Id, ct);

        _context.BlogPosts.Add(entity);
        await _context.SaveChangesAsync(ct);
        return await ToDtoAsync(entity, ct);
    }

    public async Task<BlogPostDto> UpdateAsync(Guid id, string userId, string title, string content, string summary, string tags,
        string? slug, string? coverImageUrl, CancellationToken ct = default)
    {
        var entity = await FindOwnedAsync(id, userId, ct);

        entity.Title = title;
        entity.Content = content;
        entity.Summary = summary;
        entity.Tags = tags;
        entity.CoverImageUrl = coverImageUrl;

        // Slug yalnızca açıkça değiştirilirse güncellenir — yayınlanmış linkler kırılmasın.
        if (!string.IsNullOrWhiteSpace(slug) && SlugHelper.Generate(slug) != entity.Slug)
            entity.Slug = await ResolveSlugAsync(slug, title, entity.Id, ct);
        else if (string.IsNullOrEmpty(entity.Slug))
            entity.Slug = await ResolveSlugAsync(null, title, entity.Id, ct);

        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
        return await ToDtoAsync(entity, ct);
    }

    public async Task<BlogPostDto> SetPublishedAsync(Guid id, string userId, bool isPublished, CancellationToken ct = default)
    {
        var entity = await FindOwnedAsync(id, userId, ct);

        if (entity.IsPublished != isPublished)
        {
            entity.IsPublished = isPublished;
            // İlk yayın tarihini koru; yayından kaldırıp tekrar yayınlamak tarihi değiştirmez.
            if (isPublished && entity.PublishedAt is null)
                entity.PublishedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(ct);
        }

        return await ToDtoAsync(entity, ct);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var entity = await FindOwnedAsync(id, userId, ct);
        entity.IsDeleted = true;
        entity.IsPublished = false;
        entity.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync(ct);
    }

    // ── Yardımcılar ────────────────────────────────────────

    private async Task<BlogPost> FindOwnedAsync(Guid id, string userId, CancellationToken ct)
        => await Active.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId, ct)
           ?? throw new KeyNotFoundException($"Blog yazısı bulunamadı: {id}");

    /// <summary>
    /// İstenen (yoksa başlıktan üretilen) slug'ı normalize eder ve benzersiz hale getirir:
    /// "yazi", "yazi-2", "yazi-3"...
    /// </summary>
    private async Task<string> ResolveSlugAsync(string? requested, string title, Guid currentId, CancellationToken ct)
    {
        var baseSlug = SlugHelper.Generate(string.IsNullOrWhiteSpace(requested) ? title : requested);
        if (baseSlug.Length == 0)
        {
            if (!string.IsNullOrWhiteSpace(requested))
                throw new InvalidOperationException("Slug yalnızca harf, rakam ve tire içermeli.");
            baseSlug = "yazi";
        }

        var taken = await Active
            .Where(b => b.Id != currentId && (b.Slug == baseSlug || b.Slug.StartsWith(baseSlug + "-")))
            .Select(b => b.Slug)
            .ToListAsync(ct);

        if (!taken.Contains(baseSlug)) return baseSlug;

        for (var i = 2; ; i++)
        {
            var candidate = $"{baseSlug}-{i}";
            if (!taken.Contains(candidate)) return candidate;
        }
    }

    private async Task<string> GetAuthorNameAsync(string userId, CancellationToken ct)
    {
        var user = await _context.Users
            .Where(u => u.Id == userId)
            .Select(u => new { u.FirstName, u.LastName })
            .FirstOrDefaultAsync(ct);
        return user is null ? string.Empty : $"{user.FirstName} {user.LastName}".Trim();
    }

    private async Task<BlogPostDto> ToDtoAsync(BlogPost b, CancellationToken ct)
    {
        var authorName = await GetAuthorNameAsync(b.UserId, ct);
        return new BlogPostDto(
            b.Id, b.Title, b.Slug, b.Summary, b.Content, b.Tags, b.CoverImageUrl, b.IsPublished, b.PublishedAt,
            b.ViewCount, b.UserId, authorName, b.CreatedAt, b.UpdatedAt);
    }
}
