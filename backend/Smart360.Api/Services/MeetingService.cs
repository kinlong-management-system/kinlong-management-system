using Microsoft.EntityFrameworkCore;
using Smart360.Api.Data;
using Smart360.Api.Dtos;
using Smart360.Api.Models;

namespace Smart360.Api.Services;

public interface IMeetingService
{
    Task<List<MeetingDto>> GetAllAsync(string? search);
    Task<List<MeetingDto>> GetRecentAsync(int count);
    Task<MeetingDto> CreateAsync(MeetingRequest request);
}

public class MeetingService : IMeetingService
{
    private readonly Smart360DbContext _db;
    private readonly DataScope _scope;
    private readonly CurrentUser _me;

    public MeetingService(Smart360DbContext db, DataScope scope, CurrentUser me)
    {
        _db = db;
        _scope = scope;
        _me = me;
    }

    public async Task<List<MeetingDto>> GetAllAsync(string? search)
    {
        var query = _scope.Meetings();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(m => m.Title.ToLower().Contains(term)
                                  || m.Client!.Name.ToLower().Contains(term));
        }

        var meetings = await query.OrderByDescending(m => m.ScheduledAt).ToListAsync();
        return meetings.Select(ToDto).ToList();
    }

    public async Task<List<MeetingDto>> GetRecentAsync(int count)
    {
        var meetings = await _scope.Meetings()
            .OrderByDescending(m => m.ScheduledAt)
            .Take(count)
            .ToListAsync();

        return meetings.Select(ToDto).ToList();
    }

    public async Task<MeetingDto> CreateAsync(MeetingRequest request)
    {
        var meeting = new Meeting
        {
            Title = request.Title,
            ClientId = request.ClientId,
            OwnerId = _me.Id,
            ScheduledAt = request.ScheduledAt.ToUniversalTime(),
            Location = request.Location,
            MeetingType = request.MeetingType,
            Notes = request.Notes,
            Status = request.ScheduledAt > DateTime.UtcNow ? "Scheduled" : "Completed",
            CreatedAt = DateTime.UtcNow
        };

        _db.Meetings.Add(meeting);
        await _db.SaveChangesAsync();

        // Load the client and owner names so the response is complete
        meeting.Client = await _db.Clients.FindAsync(meeting.ClientId);
        meeting.Owner = await _db.Users.FindAsync(meeting.OwnerId);
        return ToDto(meeting);
    }

    private static MeetingDto ToDto(Meeting m) =>
        new(m.Id, m.Title, m.ClientId, m.Client?.Name ?? "", m.OwnerId, m.Owner?.FullName ?? "",
            m.ScheduledAt, m.Location, m.MeetingType, m.Notes, m.Status);
}
