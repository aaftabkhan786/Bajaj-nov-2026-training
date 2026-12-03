using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class InsurancePolicy : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string PolicyNumber { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [Required]
    public int AgentId { get; set; }

    [Required]
    public int InsuranceTypeId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PremiumAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal CoverageAmount { get; set; }

    [Required]
    [StringLength(20)]
    public string PolicyStatus { get; set; }

    public Customer Customer { get; set; }

    public Agent Agent { get; set; }

    public InsuranceType InsuranceType { get; set; }

    public InsurancePolicy()
    {
    }

    public InsurancePolicy(int customerId, int agentId, int insuranceTypeId,
        string policyNumber, DateTime startDate, DateTime endDate,
        decimal premiumAmount, decimal coverageAmount)
    {
        CustomerId = customerId;
        AgentId = agentId;
        InsuranceTypeId = insuranceTypeId;
        PolicyNumber = policyNumber;
        StartDate = startDate;
        EndDate = endDate;
        PremiumAmount = premiumAmount;
        CoverageAmount = coverageAmount;
        PolicyStatus = "Active";
    }
}