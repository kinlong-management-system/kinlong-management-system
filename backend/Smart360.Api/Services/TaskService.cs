using Microsoft.EntityFrameworkCore;
using Smart360.Api.Data;
using Smart360.Api.Dtos;
using Smart360.Api.Models;

namespace Smart360.Api.Services;

public interface ITaskService
{
    Task<List<TaskDto>> GetAllAsync();
    Task<List<TaskDto>> GetUrgentAsync(int count);
    Task<TaskDto> CreateAsync(TaskRequest request);
    Task<TaskDto?> ChangeStatusAsync(int id, string status);
}

public class TaskService : ITaskService
{
    private readonly Smart360DbContext _db;
    private readonly DataScope _scope;
    private readonly CurrentUser _me;

    public TaskService(Smart360DbContext db, DataScope scope, CurrentUser me)
    {
        _db = db;
        _scope = scope;
        _me = me;
    }

    public async Task<List<TaskDto>> GetAllAsync()
    {
        var tasks = await _scope.Tasks().OrderBy(t => t.DueAt).ToListAsync();
        return tasks.Select(ToDto).ToList();
    }

    /// Tasks that are not finished yet, with the most overdue / soonest due first.
    public async Task<List<TaskDto>> GetUrgentAsync(int count)
    {
        var tasks = await _scope.Tasks()
            .Where(t => t.Status != TaskStatuses.Completed && t.Status != TaskStatuses.Canceled)
            .OrderBy(t => t.DueAt)
            .Take(count)
            .ToListAsync();

        return tasks.Select(ToDto).ToList();
    }

    public async Task<TaskDto> CreateAsync(TaskRequest request)
    {
        var task = new FollowUpTask
        {
            Title = request.Title,
            Description = request.Description,
            ClientId = request.ClientId,
            MeetingId = request.MeetingId,
            AssigneeId = request.AssigneeId,
            CreatedById = _me.Id,
            Priority = request.Priority,
            Status = TaskStatuses.Open,
            DueAt = request.DueAt?.ToUniversalTime(),
            CreatedAt = DateTime.UtcNow
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();

        task.Client = task.ClientId == null ? null : await _db.Clients.FindAsync(task.ClientId);
        task.Assignee = await _db.Users.FindAsync(task.AssigneeId);
        return ToDto(task);
    }

    public async Task<TaskDto?> ChangeStatusAsync(int id, string status)
    {
        if (!TaskStatuses.All.Contains(status)) return null;

        var task = await _scope.Tasks().FirstOrDefaultAsync(t => t.Id == id);
        if (task == null) return null;

        task.Status = status;
        task.CompletedAt = status == TaskStatuses.Completed ? DateTime.UtcNow : null;

        await _db.SaveChangesAsync();
        return ToDto(task);
    }

    private static TaskDto ToDto(FollowUpTask t)
    {
        var isUnfinished = t.Status != TaskStatuses.Completed && t.Status != TaskStatuses.Canceled;
        var isOverdue = isUnfinished && t.DueAt != null && t.DueAt < DateTime.UtcNow;

        return new TaskDto(t.Id, t.Title, t.Description, t.ClientId, t.Client?.Name ?? "",
            t.AssigneeId, t.Assignee?.FullName ?? "", t.Priority, t.Status, t.DueAt, isOverdue);
    }
}
