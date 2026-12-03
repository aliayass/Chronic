using Chronic.Domain.Common;

namespace Chronic.Domain.Entities;

public class BlogPost : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    /// <summary>URL'de kullanılan benzersiz kısa ad (ör. "clean-architecture-notlarim").</summary>
    public string Slug { get; set; } = string.Empty;
    /// <summary>Liste ve paylaşım önizlemeleri için kısa özet.</summary>
    public string Summary { get; set; } = string.Empty;
    /// <summary>TipTap JSON (string) — notlarla aynı format.</summary>
    public string Content { get; set; } = string.Empty;
    /// <summary>Virgülle ayrılmış etiketler.</summary>
    public string Tags { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public bool IsPublished { get; set; }
    public DateTime? PublishedAt { get; set; }
    public int ViewCount { get; set; }
    public string UserId { get; set; } = string.Empty;
}
