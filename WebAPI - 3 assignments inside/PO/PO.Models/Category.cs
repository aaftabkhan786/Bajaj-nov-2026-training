using PO.Models;
using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Category : BaseEntity
{
    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    // Navigation Property
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}