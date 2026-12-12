namespace Smart360.Api.Dtos;

public record LoginRequest(string Email, string Password);

public record UserDto(int Id, string FullName, string Email, string Role, string Zone, string Department, bool IsActive);

public record LoginResponse(string Token, UserDto User);
