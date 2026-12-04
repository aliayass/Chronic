using Chronic.Application.DTOs.Projects;
using Chronic.Application.Interfaces.Projects;
using Chronic.Domain.Entities;
using Chronic.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Chronic.Persistence.Repositories;

/// <summary>
/// Görevler. Sahiplik <see cref="TaskItem.UserId"/> ile kontrol edilir; <c>ProjectId</c> boş olan
/// görevler "Gelen kutusu"ndadır. Silinmiş (soft delete) projenin görevleri hiçbir sorguda görünmez.
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly ApplicationDbContext _context;

    public TaskRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    private static TaskDto ToDto(TaskItem t) =>
        new(t.Id, t.Title, t.Description, t.Status, t.ProjectId, t.CreatedAt, t.UpdatedAt, t.Priority, t.DueDate, t.Project?.Name);

    /// <summary>Kullanıcının görünür görevleri (silinmemiş, projesi silinmemiş).</summary>
    private IQueryable<TaskItem> Visible(string userId) =>
        _context.Tasks
            .Include(t => t.Project)
            .Where(t => t.UserId == userId && !t.IsDeleted && (t.ProjectId == null || !t.Project!.IsDeleted));

    public async Task<List<TaskDto>> GetAllByUserAsync(string userId, CancellationToken ct = default)
    {
        var tasks = await Visible(userId).OrderByDescending(t => t.CreatedAt).ToListAsync(ct);
        return tasks.Select(ToDto).ToList();
    }

    private async Task<TaskItem> GetOwnedOrThrowAsync(Guid id, string userId, CancellationToken ct) =>
        await Visible(userId).FirstOrDefaultAsync(t => t.Id == id, ct)
        ?? throw new KeyNotFoundException($"Görev bulunamadı: {id}");

    /// <summary>Hedef proje bu kullanıcıya ait değilse 404 (başkasının projesinin varlığı sızdırılmaz).</summary>
    private async Task<Project?> GetOwnedProjectOrThrowAsync(Guid? projectId, string userId, CancellationToken ct)
    {
        if (projectId is null) return null;
        return await _context.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId && !p.IsDeleted, ct)
            ?? throw new KeyNotFoundException($"Proje bulunamadı: {projectId}");
    }

    public async Task<TaskDto> GetByIdAsync(Guid id, string userId, CancellationToken ct = default)
        => ToDto(await GetOwnedOrThrowAsync(id, userId, ct));

    public async Task<List<TaskDto>> GetByProjectAsync(Guid projectId, string userId, CancellationToken ct = default)
    {
        await GetOwnedProjectOrThrowAsync(projectId, userId, ct);
        var tasks = await Visible(userId).Where(t => t.ProjectId == projectId).OrderBy(t => t.CreatedAt).ToListAsync(ct);
        return tasks.Select(ToDto).ToList();
    }

    public async Task<TaskDto> CreateAsync(string title, string description, Guid? projectId, string userId, string priority = "Medium", DateTime? dueDate = null, CancellationToken ct = default)
    {
        var project = await GetOwnedProjectOrThrowAsync(projectId, userId, ct);

        var task = new TaskItem
        {
            Title = title,
            Description = description,
            UserId = userId,
            ProjectId = project?.Id,
            Project = project,
            Status = "Todo",
            Priority = priority,
            DueDate = dueDate
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync(ct);
        return ToDto(task);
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
        return ToDto(task);
    }

    public async Task<TaskDto> UpdateStatusAsync(Guid id, string status, string userId, CancellationToken ct = default)
    {
        var task = await GetOwnedOrThrowAsync(id, userId, ct);

        task.Status = status;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return ToDto(task);
    }

    public async Task<TaskDto> MoveAsync(Guid id, Guid? projectId, string userId, CancellationToken ct = default)
    {
        var task = await GetOwnedOrThrowAsync(id, userId, ct);
        var project = await GetOwnedProjectOrThrowAsync(projectId, userId, ct);

        task.ProjectId = project?.Id;
        task.Project = project;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
        return ToDto(task);
    }

    public async Task DeleteAsync(Guid id, string userId, CancellationToken ct = default)
    {
        var task = await GetOwnedOrThrowAsync(id, userId, ct);

        task.IsDeleted = true;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);
    }
}
