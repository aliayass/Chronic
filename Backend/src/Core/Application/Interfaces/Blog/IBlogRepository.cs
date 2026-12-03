using Chronic.Application.DTOs.Blog;

namespace Chronic.Application.Interfaces.Blog;

public interface IBlogRepository
{
    /// <summary>Herkese açık: yalnızca yayınlanmış yazılar.</summary>
    Task<List<BlogPostListItemDto>> GetPublishedAsync(CancellationToken ct = default);

    /// <summary>Herkese açık: slug ile yayınlanmış yazı; bulunamazsa null. Okunma sayısını artırır.</summary>
    Task<BlogPostDto?> GetPublishedBySlugAsync(string slug, bool incrementViews, CancellationToken ct = default);

    /// <summary>Kullanıcının tüm yazıları (taslaklar dahil).</summary>
    Task<List<BlogPostListItemDto>> GetAllByUserAsync(string userId, CancellationToken ct = default);

    Task<BlogPostDto> GetByIdAsync(Guid id, string userId, CancellationToken ct = default);

    Task<BlogPostDto> CreateAsync(string userId, string title, string content, string summary, string tags,
        string? slug, string? coverImageUrl, bool isPublished, CancellationToken ct = default);

    Task<BlogPostDto> UpdateAsync(Guid id, string userId, string title, string content, string summary, string tags,
        string? slug, string? coverImageUrl, CancellationToken ct = default);

    Task<BlogPostDto> SetPublishedAsync(Guid id, string userId, bool isPublished, CancellationToken ct = default);

    Task DeleteAsync(Guid id, string userId, CancellationToken ct = default);

    Task<int> GetTotalViewsByUserAsync(string userId, CancellationToken ct = default);
}
