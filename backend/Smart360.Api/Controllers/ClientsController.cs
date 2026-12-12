using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart360.Api.Dtos;
using Smart360.Api.Services;

namespace Smart360.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clients;

    public ClientsController(IClientService clients)
    {
        _clients = clients;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search) => Ok(await _clients.GetAllAsync(search));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOne(int id)
    {
        var client = await _clients.GetByIdAsync(id);
        return client == null ? NotFound() : Ok(client);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ClientRequest request)
    {
        var created = await _clients.CreateAsync(request);
        return CreatedAtAction(nameof(GetOne), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ClientRequest request)
    {
        var updated = await _clients.UpdateAsync(id, request);
        return updated == null ? NotFound() : Ok(updated);
    }
}
