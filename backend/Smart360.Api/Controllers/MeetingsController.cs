using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart360.Api.Dtos;
using Smart360.Api.Services;

namespace Smart360.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/meetings")]
public class MeetingsController : ControllerBase
{
    private readonly IMeetingService _meetings;

    public MeetingsController(IMeetingService meetings)
    {
        _meetings = meetings;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search) => Ok(await _meetings.GetAllAsync(search));

    [HttpPost]
    public async Task<IActionResult> Create(MeetingRequest request) => Ok(await _meetings.CreateAsync(request));
}
