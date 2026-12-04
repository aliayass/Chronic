using Chronic.Domain.Common;

namespace Chronic.Domain.Entities;

public class Note : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Guid? ParentId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public bool IsPinned { get; set; }
    public string Tags { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Herkese açık salt okunur bağlantının anahtarı (<c>/s/{ShareToken}</c>); <c>null</c> = paylaşılmıyor.
    /// İptal edilince null'a döner; yeniden paylaşımda yeni anahtar üretilir (eski bağlantı geri gelmez).
    /// </summary>
    public string? ShareToken { get; set; }
    public DateTime? SharedAt { get; set; }
}
