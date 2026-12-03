using System.Security.Principal;

namespace BA.Entities.Entities;

public class Branch : BaseEntity
{
    public string BranchName { get; set; } = string.Empty;

    public string IFSCCode { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    // Navigation Properties

    public ICollection<Employee> Employees { get; set; }
        = new List<Employee>();

    public ICollection<Account> Accounts { get; set; }
        = new List<Account>();
}