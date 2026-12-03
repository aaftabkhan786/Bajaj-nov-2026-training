
using Bajaj.Corporate.Events.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Event
{
    [Key]
    public int EventId { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    public int EventCategoryId { get; set; }

    [Required]
    public int VenueId { get; set; }

    [Required]
    public int OrganizerId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(255)]
    public string? BannerUrl { get; set; }

    [Required]
    public DateTime StartDateTime { get; set; }

    [Required]
    public DateTime EndDateTime { get; set; }

    public DateTime? RegistrationDeadline { get; set; }

    public int? MaxAttendees { get; set; }

    [Required]
    public EventStatus Status { get; set; } = EventStatus.Draft;

    public bool IsMandatory { get; set; } = false;

    // Navigation Properties
    public Organization? Organization { get; set; }

    public EventCategory? EventCategory { get; set; }

    public Venue? Venue { get; set; }

    public Employee? Organizer { get; set; }

    public ICollection<EventSession> EventSessions { get; set; } = new List<EventSession>();

    public ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

    public ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();
}
