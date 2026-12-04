using Chronic.Application.DTOs.Projects;

namespace Chronic.Application.Interfaces.Projects;

/// <summary>
/// Görev işlemleri. Tüm metotlar userId alır; görev (ya da hedef proje) bu kullanıcıya ait değilse
/// KeyNotFoundException fırlatılır (başka kullanıcının görevinin varlığı sızdırılmaz).
/// </summary>
public interface ITaskRepository
{
    Task<List<TaskDto>> GetAllByUserAsync(string userId, CancellationToken ct = default);
    Task<TaskDto> GetByIdAsync(Guid id, string userId, CancellationToken ct = default);
    Task<List<TaskDto>> GetByProjectAsync(Guid projectId, string userId, CancellationToken ct = default);
    Task<TaskDto> CreateAsync(string title, string description, Guid? projectId, string userId, string priority = "Medium", DateTime? dueDate = null, CancellationToken ct = default);
    Task<TaskDto> UpdateAsync(Guid id, string userId, string title, string description, string status, string priority = "Medium", DateTime? dueDate = null, CancellationToken ct = default);
    Task<TaskDto> UpdateStatusAsync(Guid id, string status, string userId, CancellationToken ct = default);
    /// <summary>Görevi projeye taşır ya da (<paramref name="projectId"/> null) Gelen kutusuna alır.</summary>
    Task<TaskDto> MoveAsync(Guid id, Guid? projectId, string userId, CancellationToken ct = default);
    Task DeleteAsync(Guid id, string userId, CancellationToken ct = default);
}
