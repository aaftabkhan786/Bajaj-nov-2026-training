using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class PaymentOrderItem
{
    [Key]
    public int PaymentOrderItemId { get; set; }

    public int PaymentOrderId { get; set; }
    public int ProductId { get; set; }

    [Required, MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }
    public int Size { get; set; }
    public decimal UnitPrice { get; set; }
    public int Discount { get; set; }
    public decimal LineTotal { get; set; }
}
