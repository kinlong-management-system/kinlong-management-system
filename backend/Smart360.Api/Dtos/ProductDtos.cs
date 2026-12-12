namespace Smart360.Api.Dtos;

public record ProductDto(int Id, string Name, string Code, string Category, string Description, string Source, bool IsVerified);
