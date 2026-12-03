using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Supplier : BaseEntity
{
    [Required]
    public string SupplierName { get; set; } = string.Empty;

    [Phone]
    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    // Navigation Property
    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}