namespace Smart360.Api.Dtos;

public record MeetingDto(
    int Id, string Title, int ClientId, string ClientName, int OwnerId, string OwnerName,
    DateTime ScheduledAt, string Location, string MeetingType, string Notes, string Status);

public record MeetingRequest(
    string Title, int ClientId, DateTime ScheduledAt, string Location, string MeetingType, string Notes);
