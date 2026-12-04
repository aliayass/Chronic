using System.ComponentModel.DataAnnotations;

namespace Chronic.Application.DTOs.Account;

/// <summary>GET/PUT /api/account yanıtı.</summary>
public record AccountProfileDto(string FirstName, string LastName, string Email);

public record UpdateProfileDto(
    [Required, StringLength(100)] string FirstName,
    [Required, StringLength(100)] string LastName);

/// <summary>POST /api/auth/change-password gövdesi.</summary>
public record ChangePasswordDto(
    [Required, StringLength(128)] string CurrentPassword,
    [Required, StringLength(128, MinimumLength = 8)] string NewPassword);

/// <summary>DELETE /api/account gövdesi — silme işlemi şifreyle onaylanır.</summary>
public record DeleteAccountDto([Required, StringLength(128)] string Password);

/// <summary>
/// GET /api/account/export: kullanıcının tüm (silinmemiş) içeriği, insan tarafından okunabilir JSON.
/// Ortak (sahipsiz) sözlük terimleri dahil değildir.
/// </summary>
public record AccountExportDto(
    DateTime ExportedAt,
    AccountProfileDto Profile,
    List<ExportNoteDto> Notes,
    List<ExportProjectDto> Projects,
    List<ExportTaskDto> Tasks,
    List<ExportJournalDto> Journals,
    List<ExportDictionaryTermDto> DictionaryTerms);

public record ExportNoteDto(Guid Id, string Title, string Content, Guid? ParentId, bool IsPinned, string Tags, string Category, DateTime CreatedAt, DateTime? UpdatedAt);

public record ExportProjectDto(Guid Id, string Name, string Description, DateTime CreatedAt, DateTime? UpdatedAt);

public record ExportTaskDto(Guid Id, string Title, string Description, Guid? ProjectId, string Status, string Priority, DateTime? DueDate, DateTime CreatedAt, DateTime? UpdatedAt);

public record ExportJournalDto(Guid Id, string Title, string Content, string Mood, string Tags, DateTime CreatedAt, DateTime? UpdatedAt);

public record ExportDictionaryTermDto(Guid Id, string Term, string Definition, string Category, DateTime CreatedAt, DateTime? UpdatedAt);
