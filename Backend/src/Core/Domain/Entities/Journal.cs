using Chronic.Domain.Common;

namespace Chronic.Domain.Entities;

public class Journal : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Mood { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Tags { get; set; } = string.Empty;
}
