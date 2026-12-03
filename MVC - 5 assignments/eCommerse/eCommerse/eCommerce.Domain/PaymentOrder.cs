using System.ComponentModel.DataAnnotations;

namespace eCommerce.Domain;

public class PaymentOrder
{
    [Key]
    public int PaymentOrderId { get; set; }

    public int CartId { get; set; }

    [Required, MaxLength(100)]
    public string ProviderOrderId { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? ProviderPaymentId { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "Pending";

    [Required, MaxLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? CustomerEmail { get; set; }

    [MaxLength(500)]
    public string CustomerAddress { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public ICollection<PaymentOrderItem> Items { get; set; } = new List<PaymentOrderItem>();
}
