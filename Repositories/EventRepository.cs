using Microsoft.EntityFrameworkCore;
using AvanceWayze.Data;
using AvanceWayze.Models;

namespace AvanceWayze.Repositories;

public class EventRepository : IEventRepository
{
    private readonly AppDbContext _context;

    public EventRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Event>> GetByUserIdAsync(int userId)
    {
        return await _context.Events
            .Where(e => e.UserId == userId)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<Event?> GetByIdAsync(int id, int userId)
    {
        return await _context.Events
            .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
    }

    public async Task<Event> CreateAsync(Event evt)
    {
        _context.Events.Add(evt);
        await _context.SaveChangesAsync();
        return evt;
    }

    public async Task<Event> UpdateAsync(Event evt)
    {
        _context.Events.Update(evt);
        await _context.SaveChangesAsync();
        return evt;
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var evt = await GetByIdAsync(id, userId);
        if (evt == null) return false;
        _context.Events.Remove(evt);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<Event>> GetPendingNotificationsAsync()
    {
        var now = DateTime.UtcNow;
        return await _context.Events
            .Include(e => e.Notifications)
            .Include(e => e.User)
            .Where(e => e.NotifyBefore
                && !e.Completed
                && e.EventDate > now
                && !e.Notifications.Any(n => n.Sent))
            .ToListAsync();
    }

    public async Task MarkNotificationSentAsync(int notificationId)
    {
        var notif = await _context.Notifications.FindAsync(notificationId);
        if (notif != null)
        {
            notif.Sent = true;
            notif.SentAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }
}
