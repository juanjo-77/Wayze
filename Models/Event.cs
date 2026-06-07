using System.ComponentModel.DataAnnotations;

namespace AvanceWayze.Models;

public class Event
{
    public int Id { get; set; }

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

    public bool Completed { get; set; } = false;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
