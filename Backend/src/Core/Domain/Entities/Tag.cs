using Chronic.Domain.Common;

namespace Chronic.Domain.Entities;

public class Tag : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#000000";
}
