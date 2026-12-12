using Microsoft.EntityFrameworkCore;
using Smart360.Api.Dtos;
using Smart360.Api.Models;

namespace Smart360.Api.Services;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync();
}

/// Collects the numbers shown on the Overview page.
public class DashboardService : IDashboardService
{
    private readonly DataScope _scope;
    private readonly IMeetingService _meetings;
    private readonly ITaskService _tasks;

    public DashboardService(DataScope scope, IMeetingService meetings, ITaskService tasks)
    {
        _scope = scope;
        _meetings = meetings;
        _tasks = tasks;
    }

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var totalClients = await _scope.Clients().CountAsync();
        var meetingsThisMonth = await _scope.Meetings().CountAsync(m => m.ScheduledAt >= startOfMonth);

        // Pull the small task list once and count in memory
        var taskStatuses = await _scope.Tasks().Select(t => new { t.Status, t.DueAt }).ToListAsync();
        var finished = new[] { TaskStatuses.Completed, TaskStatuses.Canceled };

        var openTasks = taskStatuses.Count(t => !finished.Contains(t.Status));
        var overdueTasks = taskStatuses.Count(t => !finished.Contains(t.Status) && t.DueAt != null && t.DueAt < now);
        var completed = taskStatuses.Count(t => t.Status == TaskStatuses.Completed);
        var completionRate = taskStatuses.Count == 0 ? 0 : Math.Round(100.0 * completed / taskStatuses.Count, 1);

        var kpis = new DashboardKpis(totalClients, meetingsThisMonth, openTasks, overdueTasks, completionRate);

        // Meetings per month for the last six months
        var sixMonthsAgo = startOfMonth.AddMonths(-5);
        var meetingDates = await _scope.Meetings()
            .Where(m => m.ScheduledAt >= sixMonthsAgo)
            .Select(m => m.ScheduledAt)
            .ToListAsync();

        var trend = Enumerable.Range(0, 6)
            .Select(i => sixMonthsAgo.AddMonths(i))
            .Select(month => new MonthlyCount(
                month.ToString("yyyy-MM"),
                meetingDates.Count(d => d.Year == month.Year && d.Month == month.Month)))
            .ToList();

        var statusCounts = TaskStatuses.All
            .Select(s => new StatusCount(s, taskStatuses.Count(t => t.Status == s)))
            .ToList();

        var recentMeetings = await _meetings.GetRecentAsync(5);
        var urgentTasks = await _tasks.GetUrgentAsync(5);

        return new DashboardDto(kpis, trend, statusCounts, recentMeetings, urgentTasks);
    }
}
