using Chronic.Domain.Common;

namespace Chronic.Domain.Entities;

public class DictionaryTerm : BaseEntity
{
    public string Term { get; set; } = string.Empty;
    public string Definition { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Terimin sahibi. <c>null</c>: kullanıcı başına sözlükten önceki ortak terim —
    /// herkes okuyabilir, kimse değiştiremez/silemez.
    /// </summary>
    public string? UserId { get; set; }
}
