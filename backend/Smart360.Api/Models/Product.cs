namespace Smart360.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public string Category { get; set; } = "";
    public string Description { get; set; } = "";
    public string Source { get; set; } = "";
    public bool IsVerified { get; set; }
}
