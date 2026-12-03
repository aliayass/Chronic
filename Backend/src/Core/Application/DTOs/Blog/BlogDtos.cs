namespace Chronic.Application.DTOs.Blog;

/// <summary>Tam yazı (editör ve okuma sayfası).</summary>
public record BlogPostDto(
    Guid Id,
    string Title,
    string Slug,
    string Summary,
    string Content,
    string Tags,
    string? CoverImageUrl,
    bool IsPublished,
    DateTime? PublishedAt,
    int ViewCount,
    string UserId,
    string AuthorName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

/// <summary>Liste görünümü — içerik gövdesi olmadan.</summary>
public record BlogPostListItemDto(
    Guid Id,
    string Title,
    string Slug,
    string Summary,
    string Tags,
    string? CoverImageUrl,
    bool IsPublished,
    DateTime? PublishedAt,
    int ViewCount,
    string AuthorName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record CreateBlogPostDto(
    string Title,
    string Content,
    string? Summary = null,
    string? Tags = null,
    string? Slug = null,
    string? CoverImageUrl = null,
    bool IsPublished = false);

public record UpdateBlogPostDto(
    string Title,
    string Content,
    string? Summary = null,
    string? Tags = null,
    string? Slug = null,
    string? CoverImageUrl = null);

public record SetBlogPostPublishedDto(bool IsPublished);
