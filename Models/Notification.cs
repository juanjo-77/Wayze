using System.ComponentModel.DataAnnotations;

namespace AvanceWayze.Models;

public class Notification
{
    public int Id { get; set; }

    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    [MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    public DateTime SendAt { get; set; }

    public bool Sent { get; set; } = false;

    public DateTime? SentAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
