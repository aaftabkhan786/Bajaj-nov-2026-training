using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class PremiumPayment : BaseEntity
{
    [Required]
    public int InsurancePolicyId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PaymentAmount { get; set; }

    [Required]
    public DateTime PaymentDate { get; set; }

    [Required]
    [StringLength(20)]
    public string PaymentMode { get; set; }

    [Required]
    [StringLength(50)]
    public string TransactionReference { get; set; }

    [Required]
    [StringLength(20)]
    public string PaymentStatus { get; set; }

    [ForeignKey(nameof(InsurancePolicyId))]
    public InsurancePolicy InsurancePolicy { get; set; }

    public PremiumPayment()
    {
    }

    public PremiumPayment(int insurancePolicyId, decimal paymentAmount,
        string paymentMode, string transactionReference)
    {
        InsurancePolicyId = insurancePolicyId;
        PaymentAmount = paymentAmount;
        PaymentDate = DateTime.UtcNow;
        PaymentMode = paymentMode;
        TransactionReference = transactionReference;
        PaymentStatus = "Completed";
    }
}