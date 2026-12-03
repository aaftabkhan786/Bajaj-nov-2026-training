
using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public abstract class Person : BaseEntity
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Phone]
    public string Phone { get; set; } = string.Empty;
}