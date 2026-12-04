namespace Chronic.Application.DTOs.Search;

/// <summary>Arama sonucu türleri — istemci bunlara göre sayfa bağlantısı kurar.</summary>
public static class SearchResultTypes
{
    public const string Note = "note";
    public const string Task = "task";
    public const string Journal = "journal";
    public const string Project = "project";
    public const string Term = "term";
}

/// <summary>
/// GET /api/search sonucu. <see cref="Snippet"/> eşleşmenin çevresinden kısa düz metindir
/// (TipTap JSON / HTML ayıklanmış); <see cref="ProjectId"/> yalnızca görevlerde doludur.
/// </summary>
public record SearchResultDto(string Type, Guid Id, string Title, string Snippet, DateTime UpdatedAt, Guid? ProjectId = null);
