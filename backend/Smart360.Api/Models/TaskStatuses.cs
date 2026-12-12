namespace Smart360.Api.Models;

public static class TaskStatuses
{
    public const string Open = "Open";
    public const string InProgress = "In Progress";
    public const string Blocked = "Blocked";
    public const string Completed = "Completed";
    public const string Canceled = "Canceled";

    public static readonly string[] All = { Open, InProgress, Blocked, Completed, Canceled };
}
