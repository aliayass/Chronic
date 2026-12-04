using Chronic.Application.DTOs.Dictionary;

namespace Chronic.Application.Interfaces.Dictionary;

public interface IDictionaryRepository
{
    /// <summary>Kullanıcının kendi terimleri + sahipsiz ortak terimler.</summary>
    Task<List<DictionaryTermDto>> GetAllAsync(string userId, CancellationToken ct = default);

    Task<DictionaryTermDto> CreateAsync(string userId, string term, string definition, string category, CancellationToken ct = default);

    /// <summary>Yalnızca sahibi güncelleyebilir; terim yoksa, başkasına aitse veya ortaksa <c>null</c>.</summary>
    Task<DictionaryTermDto?> UpdateAsync(Guid id, string userId, string term, string definition, string category, CancellationToken ct = default);

    /// <summary>Soft-delete; yalnızca sahibi. Terim yoksa, başkasına aitse veya ortaksa <c>false</c>.</summary>
    Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default);
}
