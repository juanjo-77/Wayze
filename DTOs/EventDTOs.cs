using System.ComponentModel.DataAnnotations;

namespace AvanceWayze.DTOs;

public class CreateEventRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    public DateTime EventDate { get; set; }

    public bool NotifyBefore { get; set; } = true;

    public int NotifyMinutesBefore { get; set; } = 30;

    [MaxLength(300)]
    public string? Location { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

public class UpdateEventRequest
{
    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public DateTime? EventDate { get; set; }

    public bool? NotifyBefore { get; set; }

    public int? NotifyMinutesBefore { get; set; }

    [MaxLength(300)]
    public string? Location { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public bool? Completed { get; set; }
}

public class EventResponse
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime EventDate { get; set; }
    public bool NotifyBefore { get; set; }
    public int NotifyMinutesBefore { get; set; }
    public string? Location { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public bool Completed { get; set; }
    public string? Weather { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class EventListResponse
{
    public List<EventResponse> Events { get; set; } = new();
    public int Total { get; set; }
}
