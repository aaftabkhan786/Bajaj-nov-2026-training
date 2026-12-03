using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Models;

public class Invoice : BaseEntity
{
    public DateTime InvoiceDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    // Foreign Key
    public int OrderId { get; set; }

    // Navigation Properties
    public Order Order { get; set; } = null!;

    public ICollection<Payment> Payments { get; set; }
        = new List<Payment>();
}