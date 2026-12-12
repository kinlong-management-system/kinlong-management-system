using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart360.Api.Models;
using Smart360.Api.Services;

namespace Smart360.Api.Controllers;

/// Only the System Administrator can see the full user list.
[ApiController]
[Authorize(Roles = Roles.SystemAdministrator)]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _users.GetAllAsync());
}
