using System.Transactions;

namespace BA.Entities.Entities;

public class Account : BaseEntity
{
    public string AccountNumber { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public DateTime OpeningDate { get; set; }

    public string Status { get; set; } = "Active";

    // Foreign Keys

    public int CustomerId { get; set; }

    public int BranchId { get; set; }

    public int AccountTypeId { get; set; }

    // Navigation Properties

    public Customer Customer { get; set; } = null!;

    public Branch Branch { get; set; } = null!;

    public AccountType AccountType { get; set; } = null!;

    public ICollection<Transaction> FromTransactions { get; set; }
        = new List<Transaction>();

    public ICollection<Transaction> ToTransactions { get; set; }
        = new List<Transaction>();

    public ICollection<Card> Cards { get; set; }
        = new List<Card>();

    public ICollection<Nominee> Nominees { get; set; }
        = new List<Nominee>();
}