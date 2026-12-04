using Chronic.Domain.Common;

namespace Chronic.Domain.Entities;

public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Todo"; // Todo, InProgress, Done
    public string Priority { get; set; } = "Medium"; // Low, Medium, High
    public DateTime? DueDate { get; set; }
    /// <summary>Görevin sahibi. Sahiplik projeden değil buradan kontrol edilir.</summary>
    public string UserId { get; set; } = string.Empty;
    /// <summary>Boşsa görev "Gelen kutusu"ndadır (hiçbir projeye bağlı değil).</summary>
    public Guid? ProjectId { get; set; }
    public Project? Project { get; set; }
}
