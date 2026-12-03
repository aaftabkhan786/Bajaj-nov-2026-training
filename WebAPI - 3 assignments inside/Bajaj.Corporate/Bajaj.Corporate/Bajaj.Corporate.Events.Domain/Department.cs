
using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Department
{
    [Key]
    public int DepartmentId { get; set; }

    [Required]
    public int OrganizationId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Code { get; set; }

    // Navigation Properties
    public Organization? Organization { get; set; }

    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
