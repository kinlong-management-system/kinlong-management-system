using Microsoft.EntityFrameworkCore;
using Smart360.Api.Data;
using Smart360.Api.Dtos;
using Smart360.Api.Models;

namespace Smart360.Api.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<UserDto?> GetMyProfileAsync();
}

public class AuthService : IAuthService
{
    private readonly Smart360DbContext _db;
    private readonly ITokenService _tokens;
    private readonly CurrentUser _me;

    public AuthService(Smart360DbContext db, ITokenService tokens, CurrentUser me)
    {
        _db = db;
        _tokens = tokens;
        _me = me;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLower();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsActive);

        // Same answer for "no such user" and "wrong password" so nobody can guess which emails exist
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return null;

        return new LoginResponse(_tokens.CreateToken(user), UserService.ToDto(user));
    }

    public async Task<UserDto?> GetMyProfileAsync()
    {
        var user = await _db.Users.FindAsync(_me.Id);
        return user == null ? null : UserService.ToDto(user);
    }
}
