namespace BA.Entities.Entities;

public class TransactionType : BaseEntity
{
    public string TypeName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // Navigation Property

    public ICollection<Transaction> Transactions { get; set; }
        = new List<Transaction>();
}