namespace Smart360.Api.Models;

public class FollowUpTask
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int? MeetingId { get; set; }
    public int? ClientId { get; set; }
    public Client? Client { get; set; }
    public int AssigneeId { get; set; }
    public AppUser? Assignee { get; set; }
    public int CreatedById { get; set; }
    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = TaskStatuses.Open;
    public DateTime? DueAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
