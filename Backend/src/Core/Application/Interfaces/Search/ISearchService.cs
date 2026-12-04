using Chronic.Application.DTOs.Search;

namespace Chronic.Application.Interfaces.Search;

public interface ISearchService
{
    /// <summary>
    /// Kullanıcının notları, görevleri, günlük kayıtları, projeleri ve sözlük terimlerinde
    /// (ortak terimler dahil) büyük/küçük harf duyarsız arar; tür başına en fazla
    /// <paramref name="perTypeLimit"/> sonuç, en yeni önce.
    /// </summary>
    Task<List<SearchResultDto>> SearchAsync(string userId, string query, int perTypeLimit, CancellationToken ct = default);
}
