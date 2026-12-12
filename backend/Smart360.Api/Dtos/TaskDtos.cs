namespace Smart360.Api.Dtos;

public record TaskDto(
    int Id, string Title, string Description, int? ClientId, string ClientName,
    int AssigneeId, string AssigneeName, string Priority, string Status,
    DateTime? DueAt, bool IsOverdue);

public record TaskRequest(
    string Title, string Description, int? ClientId, int? MeetingId,
    int AssigneeId, string Priority, DateTime? DueAt);

public record TaskStatusRequest(string Status);
