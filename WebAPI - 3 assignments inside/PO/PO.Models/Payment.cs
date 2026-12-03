
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Models;

public class Payment : BaseEntity
{
    public DateTime PaymentDate { get; set; } = DateTime.Now;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    // Foreign Key
    public int OrderId { get; set; }

    // Navigation Property
    public Order Order { get; set; } = null!;
}