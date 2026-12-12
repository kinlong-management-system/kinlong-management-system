using Microsoft.EntityFrameworkCore;
using Smart360.Api.Data;
using Smart360.Api.Dtos;
using Smart360.Api.Models;

namespace Smart360.Api.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
}

public class UserService : IUserService
{
    private readonly Smart360DbContext _db;

    public UserService(Smart360DbContext db)
    {
        _db = db;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        var users = await _db.Users.AsNoTracking().OrderBy(u => u.FullName).ToListAsync();
        return users.Select(ToDto).ToList();
    }

    public static UserDto ToDto(AppUser u) =>
        new(u.Id, u.FullName, u.Email, u.Role, u.Zone, u.Department, u.IsActive);
}
