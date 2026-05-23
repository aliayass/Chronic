using Chronic.Application.DTOs.Notes;
using Chronic.Application.DTOs.Projects;

namespace Chronic.Application.DTOs.Dashboard;

public record DashboardSummaryDto(
    int TotalNotes,
    int CompletedTasks,
    int ActiveProjects,
    int BlogReadCount,
    List<NoteDto> RecentNotes,
    List<TaskDto> PendingTasks,
    // Faz 2 metrikleri
    int TasksPending,
    int NotesThisWeek,
    int CompletionRate,
    int TasksDoneToday
);

public record DashboardChartPointDto(string Date, int Count);

public record DashboardChartsDto(
    List<DashboardChartPointDto> NotesByDay,
    List<DashboardChartPointDto> TasksCreatedByDay,
    List<DashboardChartPointDto> TasksCompletedByDay,
    int Days
);
