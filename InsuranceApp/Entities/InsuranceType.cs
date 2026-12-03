using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities;

public class InsuranceType : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string TypeName { get; set; }

    [StringLength(200)]
    public string Description { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MinimumPremium { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal MaximumCoverageAmount { get; set; }

    public bool IsActive { get; set; }

    public InsuranceType()
    {
    }

    public InsuranceType(string typeName, string description,
        decimal minimumPremium, decimal maximumCoverageAmount)
    {
        TypeName = typeName;
        Description = description;
        MinimumPremium = minimumPremium;
        MaximumCoverageAmount = maximumCoverageAmount;
        IsActive = true;
    }
}
