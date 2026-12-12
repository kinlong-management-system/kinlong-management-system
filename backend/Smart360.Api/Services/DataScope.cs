using Microsoft.EntityFrameworkCore;
using Smart360.Api.Data;
using Smart360.Api.Models;

namespace Smart360.Api.Services;

/// The single place that decides which records a person is allowed to see.
///   - General Manager / Administrator : everything
///   - Sales Manager / Technical Manager: everything in their zone
///   - Everyone else                    : only their own records
public class DataScope
{
    private readonly Smart360DbContext _db;
    private readonly CurrentUser _me;

    public DataScope(Smart360DbContext db, CurrentUser me)
    {
        _db = db;
        _me = me;
    }

    public IQueryable<Client> Clients()
    {
        var clients = _db.Clients.Include(c => c.Owner).AsQueryable();
        if (_me.SeesEverything) return clients;
        if (_me.SeesWholeZone) return clients.Where(c => c.Owner!.Zone == _me.Zone);
        return clients.Where(c => c.OwnerId == _me.Id);
    }

    public IQueryable<Meeting> Meetings()
    {
        var meetings = _db.Meetings.Include(m => m.Client).Include(m => m.Owner).AsQueryable();
        if (_me.SeesEverything) return meetings;
        if (_me.SeesWholeZone) return meetings.Where(m => m.Owner!.Zone == _me.Zone);
        return meetings.Where(m => m.OwnerId == _me.Id);
    }

    public IQueryable<FollowUpTask> Tasks()
    {
        var tasks = _db.Tasks.Include(t => t.Client).Include(t => t.Assignee).AsQueryable();
        if (_me.SeesEverything) return tasks;
        if (_me.SeesWholeZone) return tasks.Where(t => t.Assignee!.Zone == _me.Zone);
        return tasks.Where(t => t.AssigneeId == _me.Id || t.CreatedById == _me.Id);
    }
}
