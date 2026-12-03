using Chronic.Application.DTOs.Journals;

namespace Chronic.Application.Interfaces.Journals;

public interface IJournalRepository
{
    Task<List<JournalDto>> GetAllByUserAsync(string userId, CancellationToken ct = default);
    Task<JournalDto?> GetByIdAsync(Guid id, string userId, CancellationToken ct = default);
    Task<JournalDto> CreateAsync(string title, string content, string mood, string userId, string tags = "", CancellationToken ct = default);
    Task<JournalDto> UpdateAsync(Guid id, string title, string content, string mood, string userId, string tags = "", CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, string userId, CancellationToken ct = default);
}
