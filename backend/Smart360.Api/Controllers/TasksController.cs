using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart360.Api.Dtos;
using Smart360.Api.Services;

namespace Smart360.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _tasks;

    public TasksController(ITaskService tasks)
    {
        _tasks = tasks;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _tasks.GetAllAsync());

    [HttpPost]
    public async Task<IActionResult> Create(TaskRequest request) => Ok(await _tasks.CreateAsync(request));

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, TaskStatusRequest request)
    {
        var updated = await _tasks.ChangeStatusAsync(id, request.Status);
        return updated == null ? NotFound() : Ok(updated);
    }
}
