namespace BA.Entities.Entities;

public class Beneficiary : BaseEntity
{
    public string BeneficiaryName { get; set; } = string.Empty;

    public string AccountNumber { get; set; } = string.Empty;

    public string IFSCCode { get; set; } = string.Empty;

    public string BankName { get; set; } = string.Empty;

    // Foreign Key

    public int CustomerId { get; set; }

    // Navigation Property

    public Customer Customer { get; set; } = null!;
}