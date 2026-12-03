using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class Beneficiary : BaseEntity
{
    [Required]
    public int InsurancePolicyId { get; set; }

    [Required]
    [StringLength(100)]
    public string BeneficiaryName { get; set; }

    [Required]
    [StringLength(50)]
    public string Relationship { get; set; }

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [StringLength(15)]
    public string PhoneNumber { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal SharePercentage { get; set; }

    [ForeignKey(nameof(InsurancePolicyId))]
    public InsurancePolicy InsurancePolicy { get; set; }

    public Beneficiary()
    {
    }

    public Beneficiary(int insurancePolicyId, string beneficiaryName,
        string relationship, DateTime dateOfBirth, string phoneNumber,
        decimal sharePercentage)
    {
        InsurancePolicyId = insurancePolicyId;
        BeneficiaryName = beneficiaryName;
        Relationship = relationship;
        DateOfBirth = dateOfBirth;
        PhoneNumber = phoneNumber;
        SharePercentage = sharePercentage;
    }
}