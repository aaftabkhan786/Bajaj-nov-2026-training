
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class EventCategory
{
    [Key]
    public int EventCategoryId { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [MaxLength(7)]
    public string? ColorCode { get; set; }

    [MaxLength(50)]
    public string? Icon { get; set; }

    // Navigation Properties
    public Organization? Organization { get; set; }

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
