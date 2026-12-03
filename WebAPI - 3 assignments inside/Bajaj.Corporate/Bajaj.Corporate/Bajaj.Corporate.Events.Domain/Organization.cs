
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Organization
{
    [Key]
    public int OrganizationId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Domain { get; set; } = string.Empty;

    [MaxLength(255)]
    public string? LogoUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public ICollection<Department> Departments { get; set; } = new List<Department>();

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public ICollection<EventCategory> EventCategories { get; set; } = new List<EventCategory>();

    public ICollection<Venue> Venues { get; set; } = new List<Venue>();

    public ICollection<Event> Events { get; set; } = new List<Event>();
}
