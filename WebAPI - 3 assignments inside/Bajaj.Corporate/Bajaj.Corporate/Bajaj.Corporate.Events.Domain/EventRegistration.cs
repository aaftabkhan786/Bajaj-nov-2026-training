
using Bajaj.Corporate.Events.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class EventRegistration
{
    [Key]
    public int EventRegistrationId { get; set; }

    [Required]
    public int EventId { get; set; }

    [Required]
    public int EmployeeId { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    [Required]
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Registered;

    public DateTime? CheckInTime { get; set; }

    [Required]
    [MaxLength(255)]
    public string QrCodeToken { get; set; } = Guid.NewGuid().ToString("N");

    // Navigation Properties
    public Event? Event { get; set; }

    public Employee? Employee { get; set; }
}
