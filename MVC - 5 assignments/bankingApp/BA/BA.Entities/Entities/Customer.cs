using System.Security.Principal;

namespace BA.Entities.Entities;

public class Customer : Person
{
    public string CustomerNumber { get; set; } = string.Empty;

    // Navigation Properties
    public ICollection<Account> Accounts { get; set; }
        = new List<Account>();

    public ICollection<Beneficiary> Beneficiaries { get; set; }
        = new List<Beneficiary>();

    public ICollection<Loan> Loans { get; set; }
        = new List<Loan>();
}