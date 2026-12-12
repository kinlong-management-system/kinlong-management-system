namespace Smart360.Api.Dtos;

public record DashboardKpis(int TotalClients, int MeetingsThisMonth, int OpenTasks, int OverdueTasks, double CompletionRate);

public record MonthlyCount(string Month, int Count);

public record StatusCount(string Status, int Count);

public record DashboardDto(
    DashboardKpis Kpis,
    List<MonthlyCount> MeetingTrend,
    List<StatusCount> TaskStatus,
    List<MeetingDto> RecentMeetings,
    List<TaskDto> UrgentTasks);
