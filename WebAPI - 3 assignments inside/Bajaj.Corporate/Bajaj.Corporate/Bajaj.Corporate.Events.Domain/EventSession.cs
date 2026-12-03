
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class EventSession
{
    [Key]
    public int EventSessionId { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(150)]
    public string? SpeakerName { get; set; }

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [MaxLength(100)]
    public string? RoomOrTrack { get; set; }

    // Navigation Property
    public Event? Event { get; set; }
}
