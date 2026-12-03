
using Bajaj.Corporate.Events.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Venue
{
    [Key]
    public int VenueId { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public LocationType LocationType { get; set; }

    [Required]
    [MaxLength(255)]
    public string AddressOrLink { get; set; } = string.Empty;

    public int? MaxCapacity { get; set; }

    // Navigation Properties
    public Organization? Organization { get; set; }

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
