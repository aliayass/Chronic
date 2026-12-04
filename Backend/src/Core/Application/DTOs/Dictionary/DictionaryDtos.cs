using System.ComponentModel.DataAnnotations;

namespace Chronic.Application.DTOs.Dictionary;

/// <param name="IsShared">Sahipsiz ortak terim: herkes okur, kimse değiştiremez veya silemez.</param>
public record DictionaryTermDto(Guid Id, string Term, string Definition, string Category, DateTime CreatedAt, bool IsShared);

public record CreateDictionaryTermDto(
    [Required, StringLength(200)] string Term,
    [Required, StringLength(4000)] string Definition,
    [StringLength(100)] string? Category);

public record UpdateDictionaryTermDto(
    [Required, StringLength(200)] string Term,
    [Required, StringLength(4000)] string Definition,
    [StringLength(100)] string? Category);
