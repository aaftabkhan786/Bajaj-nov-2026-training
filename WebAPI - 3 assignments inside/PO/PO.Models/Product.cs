
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Models;

public class Product : BaseEntity
{
    [Required]
    public string ProductName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    // Foreign Keys
    public int CategoryId { get; set; }
    public int SupplierId { get; set; }

    // Navigation Properties
    public Category Category { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;

    public ICollection<OrderDetail> OrderDetails { get; set; }
        = new List<OrderDetail>();
}