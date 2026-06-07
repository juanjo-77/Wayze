using AvanceWayze.DTOs;

namespace AvanceWayze.Services;

public interface IEventService
{
    Task<EventListResponse> GetUserEventsAsync(int userId);
    Task<EventResponse?> GetByIdAsync(int id, int userId);
    Task<EventResponse> CreateAsync(int userId, CreateEventRequest request);
    Task<EventResponse?> UpdateAsync(int id, int userId, UpdateEventRequest request);
    Task<bool> DeleteAsync(int id, int userId);
}
