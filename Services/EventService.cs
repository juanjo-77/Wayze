using AvanceWayze.DTOs;
using AvanceWayze.Helpers;
using AvanceWayze.Models;
using AvanceWayze.Repositories;

namespace AvanceWayze.Services;

public class EventService : IEventService
{
    private readonly IEventRepository _eventRepo;
    private readonly WeatherHelper _weatherHelper;

    public EventService(IEventRepository eventRepo, WeatherHelper weatherHelper)
    {
        _eventRepo = eventRepo;
        _weatherHelper = weatherHelper;
    }

    public async Task<EventListResponse> GetUserEventsAsync(int userId)
    {
        var events = await _eventRepo.GetByUserIdAsync(userId);
        var responses = new List<EventResponse>();

        foreach (var evt in events)
        {
            responses.Add(await MapToResponse(evt));
        }

        return new EventListResponse { Events = responses, Total = responses.Count };
    }

    public async Task<EventResponse?> GetByIdAsync(int id, int userId)
    {
        var evt = await _eventRepo.GetByIdAsync(id, userId);
        if (evt == null) return null;
        return await MapToResponse(evt);
    }

    public async Task<EventResponse> CreateAsync(int userId, CreateEventRequest request)
    {
        var evt = new Event
        {
            Title = request.Title,
            Description = request.Description,
            EventDate = request.EventDate,
            NotifyBefore = request.NotifyBefore,
            NotifyMinutesBefore = request.NotifyMinutesBefore,
            Location = request.Location,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _eventRepo.CreateAsync(evt);

        if (created.NotifyBefore)
        {
            var notification = new Notification
            {
                EventId = created.Id,
                Message = $"🔔 Recuerda: {created.Title}",
                SendAt = created.EventDate.AddMinutes(-created.NotifyMinutesBefore),
                CreatedAt = DateTime.UtcNow
            };
        }

        return await MapToResponse(created);
    }

    public async Task<EventResponse?> UpdateAsync(int id, int userId, UpdateEventRequest request)
    {
        var evt = await _eventRepo.GetByIdAsync(id, userId);
        if (evt == null) return null;

        if (request.Title != null) evt.Title = request.Title;
        if (request.Description != null) evt.Description = request.Description;
        if (request.EventDate.HasValue) evt.EventDate = request.EventDate.Value;
        if (request.NotifyBefore.HasValue) evt.NotifyBefore = request.NotifyBefore.Value;
        if (request.NotifyMinutesBefore.HasValue) evt.NotifyMinutesBefore = request.NotifyMinutesBefore.Value;
        if (request.Location != null) evt.Location = request.Location;
        if (request.Latitude.HasValue) evt.Latitude = request.Latitude;
        if (request.Longitude.HasValue) evt.Longitude = request.Longitude;
        if (request.Completed.HasValue) evt.Completed = request.Completed.Value;

        var updated = await _eventRepo.UpdateAsync(evt);
        return await MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        return await _eventRepo.DeleteAsync(id, userId);
    }

    private async Task<EventResponse> MapToResponse(Event evt)
    {
        var response = new EventResponse
        {
            Id = evt.Id,
            Title = evt.Title,
            Description = evt.Description,
            EventDate = evt.EventDate,
            NotifyBefore = evt.NotifyBefore,
            NotifyMinutesBefore = evt.NotifyMinutesBefore,
            Location = evt.Location,
            Latitude = evt.Latitude,
            Longitude = evt.Longitude,
            Completed = evt.Completed,
            CreatedAt = evt.CreatedAt
        };

        if (evt.Latitude.HasValue && evt.Longitude.HasValue)
        {
            var weather = await _weatherHelper.GetWeatherAsync(evt.Latitude.Value, evt.Longitude.Value);
            if (weather != null)
            {
                response.Weather = $"{weather.Description}, {weather.Temperature}°C";
            }
        }

        return response;
    }
}
