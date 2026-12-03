using System.Security.Principal;

namespace BA.Entities.Entities;

public class AccountType : BaseEntity
{
    public string TypeName { get; set; } = string.Empty;

    public decimal MinimumBalance { get; set; }

    public string Description { get; set; } = string.Empty;

    // Navigation Property

    public ICollection<Account> Accounts { get; set; }
        = new List<Account>();
}