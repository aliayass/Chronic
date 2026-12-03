namespace Chronic.Application.Features.Blog;

/// <summary>Blog yazısı için ortak doğrulama kuralları. Hatalar 400 olarak döner (ExceptionMiddleware).</summary>
internal static class BlogPostRules
{
    public const int TitleMaxLength = 200;
    public const int SummaryMaxLength = 500;
    public const int TagsMaxLength = 300;

    public static void Validate(string title, string? summary, string? tags, string? coverImageUrl)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Başlık boş olamaz.");
        if (title.Trim().Length > TitleMaxLength)
            throw new InvalidOperationException($"Başlık en fazla {TitleMaxLength} karakter olabilir.");
        if (summary is { Length: > SummaryMaxLength })
            throw new InvalidOperationException($"Özet en fazla {SummaryMaxLength} karakter olabilir.");
        if (tags is { Length: > TagsMaxLength })
            throw new InvalidOperationException($"Etiketler en fazla {TagsMaxLength} karakter olabilir.");
        if (!string.IsNullOrWhiteSpace(coverImageUrl)
            && !(Uri.TryCreate(coverImageUrl, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)))
            throw new InvalidOperationException("Kapak görseli geçerli bir http(s) adresi olmalı.");
    }

    public static string NormalizeTags(string? tags)
        => string.Join(", ", (tags ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase));
}
