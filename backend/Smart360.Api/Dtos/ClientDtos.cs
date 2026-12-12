namespace Smart360.Api.Dtos;

public record ClientDto(
    int Id, string Name, string Sector, string City, string Zone, string Status,
    string ContactName, string Notes, int OwnerId, string OwnerName, DateTime CreatedAt);

public record ClientRequest(
    string Name, string Sector, string City, string Zone, string Status,
    string ContactName, string Notes);
