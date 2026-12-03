using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Shipper : BaseEntity
{
    [Required]
    public string CompanyName { get; set; } = string.Empty;

    [Phone]
    public string Phone { get; set; } = string.Empty;

    // Navigation Property
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}