
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    public int DepartmentId { get; set; }

    // One-to-one relationship with User
    [Required]
    public int UserId { get; set; }

    [Required]
    [MaxLength(50)]
    public string EmployeeCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation Properties
    public Organization? Organization { get; set; }

    public Department? Department { get; set; }

    public User? User { get; set; }

    public ICollection<Event> OrganizedEvents { get; set; } = new List<Event>();

    public ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();

    public ICollection<EventFeedback> EventFeedbacks { get; set; } = new List<EventFeedback>();
}
