namespace Smart360.Api.Models;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Sector { get; set; } = "";
    public string City { get; set; } = "";
    public string Zone { get; set; } = "";
    public string Status { get; set; } = "Prospect";
    public string ContactName { get; set; } = "";
    public string Notes { get; set; } = "";
    public int OwnerId { get; set; }
    public AppUser? Owner { get; set; }
    public DateTime CreatedAt { get; set; }
}
