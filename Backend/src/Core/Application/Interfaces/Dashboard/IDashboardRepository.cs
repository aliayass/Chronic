using Chronic.Application.DTOs.Dashboard;

namespace Chronic.Application.Interfaces.Dashboard;

public interface IDashboardRepository
{
    Task<DashboardChartsDto> GetChartsAsync(string userId, int days, CancellationToken ct = default);
}
