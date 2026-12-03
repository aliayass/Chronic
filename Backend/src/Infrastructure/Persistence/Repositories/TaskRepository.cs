using Chronic.Application.DTOs.Projects;
using Chronic.Application.Interfaces.Projects;
using Chronic.Domain.Entities;
using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static TaskDto ToDto(TaskItem t, string? projectName = null) =>
        new(t.Id, t.Title, t.Description, t.Status, t.ProjectId, t.CreatedAt, t.UpdatedAt, t.Priority, t.DueDate, projectName);

    public async Task<List<TaskDto>> GetAllByUserAsync(string userId, CancellationToken ct = default)
    {
        return await _context.Tasks
            .Include(t => t.Project)
            .Where(t => t.Project.UserId == userId && !t.IsDeleted && !t.Project.IsDeleted)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.ProjectId, t.CreatedAt, t.UpdatedAt, t.Priority, t.DueDate, t.Project.Name))
            .ToListAsync(ct);
    }

    // Görevi yalnızca projesi bu kullanıcıya aitse döndürür.
    private Task<TaskItem?> FindOwnedAsync(Guid id, string userId, CancellationToken ct) =>
        _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted && t.Project.UserId == userId && !t.Project.IsDeleted, ct);

    private async Task<TaskItem> GetOwnedOrThrowAsync(Guid id, string userId, CancellationToken ct) =>
        await FindOwnedAsync(id, userId, ct) ?? throw new KeyNotFoundException($"Görev bulunamadı: {id}");

    public async Task<TaskDto> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var task = await GetOwnedOrThrowAsync(id, userId, ct);
        return ToDto(task, task.Project.Name);
    }

    public async Task<List<TaskDto>> GetByProjectAsync(Guid projectId, string userId, CancellationToken ct = default)
    {
        var ownsProject = await _context.Projects
            .AnyAsync(p => p.Id == projectId && p.UserId == userId && !p.IsDeleted, ct);
        if (!ownsProject)
            throw new KeyNotFoundException($"Proje bulunamadı: {projectId}");

        return await _context.Tasks
            .Where(t => t.ProjectId == projectId && !t.IsDeleted)
            .OrderBy(t => t.CreatedAt)
            .Select(t => new TaskDto(t.Id, t.Title, t.Description, t.Status, t.ProjectId, t.CreatedAt, t.UpdatedAt, t.Priority, t.DueDate, null))
            .ToListAsync(ct);
    }

    public async Task<TaskDto> CreateAsync(string title, string description, Guid projectId, string userId, string priority = "Medium", DateTime? dueDate = null, CancellationToken ct = default)
    {
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId && !p.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Proje bulunamadı: {projectId}");

        var task = new TaskItem
        {
            Title = title,
            Description = description,
            ProjectId = project.Id,
            Status = "Todo",
            Priority = priority,
            DueDate = dueDate
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(ct);

        return ToDto(task, project.Name);
    }

    public async Task<TaskDto> UpdateAsync(Guid id, string userId, string title, string description, string status, string priority = "Medium", DateTime? dueDate = null, CancellationToken ct = default)
    {
        var task = await GetOwnedOrThrowAsync(id, userId, ct);

        task.Title = title;
        task.Description = description;
        task.Status = status;
        task.Priority = priority;
        task.DueDate = dueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return ToDto(task, task.Project.Name);
    }

    public async Task<TaskDto> UpdateStatusAsync(Guid id, string status, string userId, CancellationToken ct = default)
    {
        var task = await GetOwnedOrThrowAsync(id, userId, ct);

        task.Status = status;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        return ToDto(task, task.Project.Name);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var task = await GetOwnedOrThrowAsync(id, userId, ct);

        task.IsDeleted = true;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
