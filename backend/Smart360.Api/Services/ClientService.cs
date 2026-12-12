using Microsoft.EntityFrameworkCore;
using Smart360.Api.Data;
using Smart360.Api.Dtos;
using Smart360.Api.Models;

namespace Smart360.Api.Services;

public interface IClientService
{
    Task<List<ClientDto>> GetAllAsync(string? search);
    Task<ClientDto?> GetByIdAsync(int id);
    Task<ClientDto> CreateAsync(ClientRequest request);
    Task<ClientDto?> UpdateAsync(int id, ClientRequest request);
}

public class ClientService : IClientService
{
    private readonly Smart360DbContext _db;
    private readonly DataScope _scope;
    private readonly CurrentUser _me;

    public ClientService(Smart360DbContext db, DataScope scope, CurrentUser me)
    {
        _db = db;
        _scope = scope;
        _me = me;
    }

    public async Task<List<ClientDto>> GetAllAsync(string? search)
    {
        var query = _scope.Clients();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c => c.Name.ToLower().Contains(term)
                                  || c.City.ToLower().Contains(term)
                                  || c.Sector.ToLower().Contains(term));
        }

        var clients = await query.OrderBy(c => c.Name).ToListAsync();
        return clients.Select(ToDto).ToList();
    }

    public async Task<ClientDto?> GetByIdAsync(int id)
    {
        var client = await _scope.Clients().FirstOrDefaultAsync(c => c.Id == id);
        return client == null ? null : ToDto(client);
    }

    public async Task<ClientDto> CreateAsync(ClientRequest request)
    {
        var client = new Client
        {
            Name = request.Name,
            Sector = request.Sector,
            City = request.City,
            Zone = request.Zone,
            Status = request.Status,
            ContactName = request.ContactName,
            Notes = request.Notes,
            OwnerId = _me.Id,
            CreatedAt = DateTime.UtcNow
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        client.Owner = await _db.Users.FindAsync(client.OwnerId);
        return ToDto(client);
    }

    public async Task<ClientDto?> UpdateAsync(int id, ClientRequest request)
    {
        var client = await _scope.Clients().FirstOrDefaultAsync(c => c.Id == id);
        if (client == null) return null;

        client.Name = request.Name;
        client.Sector = request.Sector;
        client.City = request.City;
        client.Zone = request.Zone;
        client.Status = request.Status;
        client.ContactName = request.ContactName;
        client.Notes = request.Notes;

        await _db.SaveChangesAsync();
        return ToDto(client);
    }

    private static ClientDto ToDto(Client c) =>
        new(c.Id, c.Name, c.Sector, c.City, c.Zone, c.Status, c.ContactName, c.Notes,
            c.OwnerId, c.Owner?.FullName ?? "", c.CreatedAt);
}
