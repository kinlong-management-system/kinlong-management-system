namespace Smart360.Api.Models;

public class Meeting
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int OwnerId { get; set; }
    public AppUser? Owner { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Location { get; set; } = "";
    public string MeetingType { get; set; } = "Site Visit";
    public string Notes { get; set; } = "";
    public string Status { get; set; } = "Scheduled";
    public DateTime CreatedAt { get; set; }
}
