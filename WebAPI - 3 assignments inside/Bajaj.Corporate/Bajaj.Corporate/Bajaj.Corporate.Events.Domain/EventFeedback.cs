
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class EventFeedback
{
    [Key]
    public int EventFeedbackId { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }

    public string? Comments { get; set; }

    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Event? Event { get; set; }

    public Employee? Employee { get; set; }
}
