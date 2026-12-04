namespace Chronic.Application.DTOs.Projects;

public record ProjectDto(Guid Id, string Name, string Description, DateTime CreatedAt);
public record CreateProjectDto(string Name, string Description);
public record UpdateProjectDto(string Name, string Description);

public record TaskDto(Guid Id, string Title, string Description, string Status, Guid? ProjectId, DateTime CreatedAt, DateTime? UpdatedAt = null, string Priority = "Medium", DateTime? DueDate = null, string? ProjectName = null);
/// <summary><c>ProjectId</c> boşsa görev "Gelen kutusu"na eklenir.</summary>
public record CreateTaskDto(string Title, string? Description = null, Guid? ProjectId = null, string Priority = "Medium", DateTime? DueDate = null);
public record UpdateTaskDto(string Title, string Description, string Status, string Priority = "Medium", DateTime? DueDate = null);
public record UpdateTaskStatusDto(string Status);
/// <summary>Görevi başka projeye taşır; <c>ProjectId</c> null ise "Gelen kutusu"na alır.</summary>
public record MoveTaskDto(Guid? ProjectId);
