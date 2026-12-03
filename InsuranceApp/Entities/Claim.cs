using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class Claim : BaseEntity
{
    [Required]
    public int InsurancePolicyId { get; set; }

    [Required]
    [StringLength(50)]
    public string ClaimNumber { get; set; }

    [Required]
    public DateTime ClaimDate { get; set; }

    [Required]
    [StringLength(500)]
    public string ClaimDescription { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ClaimAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal ApprovedAmount { get; set; }

    [Required]
    [StringLength(20)]
    public string ClaimStatus { get; set; }

    public DateTime? SettlementDate { get; set; }

    public InsurancePolicy InsurancePolicy { get; set; }

    public Claim()
    {
    }

    public Claim(int insurancePolicyId, string claimNumber,
        string claimDescription, decimal claimAmount)
    {
        InsurancePolicyId = insurancePolicyId;
        ClaimNumber = claimNumber;
        ClaimDate = DateTime.UtcNow;
        ClaimDescription = claimDescription;
        ClaimAmount = claimAmount;
        ApprovedAmount = 0;
        ClaimStatus = "Pending";
    }
}