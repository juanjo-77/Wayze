using AvanceWayze.Models;

namespace AvanceWayze.Repositories;

public interface IEventRepository
{
    Task<List<Event>> GetByUserIdAsync(int userId);
    Task<Event?> GetByIdAsync(int id, int userId);
    Task<Event> CreateAsync(Event evt);
    Task<Event> UpdateAsync(Event evt);
    Task<bool> DeleteAsync(int id, int userId);
    Task<List<Event>> GetPendingNotificationsAsync();
    Task MarkNotificationSentAsync(int notificationId);
}
