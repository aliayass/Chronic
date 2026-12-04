namespace Chronic.Application.DTOs.Notes;

/// <summary><see cref="ShareToken"/> doluysa not <c>/s/{ShareToken}</c> adresinde herkese açık okunabilir.</summary>
public record NoteDto(Guid Id, string Title, string Content, Guid? ParentId, DateTime CreatedAt, DateTime? UpdatedAt = null, bool IsPinned = false, string Tags = "", string Category = "", string? ShareToken = null);

/// <summary>GET /api/shared/{token} — paylaşılan notun herkese açık görünümü (yazar bilgisi içermez).</summary>
public record SharedNoteDto(string Title, string Content, string Category, DateTime UpdatedAt);
public record CreateNoteDto(string Title, string Content, Guid? ParentId, string Tags = "", string Category = "");
public record UpdateNoteDto(Guid Id, string Title, string Content, string Tags = "", string Category = "");
