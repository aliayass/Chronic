using Chronic.Application.DTOs.Notes;

namespace Chronic.Application.Interfaces.Notes;

public interface INoteRepository
{
    Task<List<NoteDto>> GetAllByUserAsync(string userId, CancellationToken ct = default);
    Task<NoteDto> GetByIdAsync(Guid id, string userId, CancellationToken ct = default);
    Task<NoteDto> CreateAsync(string title, string content, Guid? parentId, string userId, string tags = "", string category = "", CancellationToken ct = default);
    Task<NoteDto> UpdateAsync(Guid id, string title, string content, string userId, string tags = "", string category = "", CancellationToken ct = default);
    Task<NoteDto> TogglePinAsync(Guid id, string userId, CancellationToken ct = default);

    /// <summary>Paylaşımı açar (anahtar yoksa üretir) ya da kapatır (anahtar silinir); idempotent.</summary>
    Task<NoteDto> SetSharingAsync(Guid id, string userId, bool shared, CancellationToken ct = default);

    /// <summary>Anahtarla paylaşılan, silinmemiş not; yoksa null.</summary>
    Task<SharedNoteDto?> GetSharedAsync(string token, CancellationToken ct = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken ct = default);
}
