namespace BA.Entities.Entities;

public class Transaction : BaseEntity
{
    public decimal Amount { get; set; }

    public DateTime TransactionDate { get; set; }

    public string Description { get; set; } = string.Empty;

    public string ReferenceNumber { get; set; } = string.Empty;

    // Foreign Key

    public int TransactionTypeId { get; set; }

    // Source Account

    public int? FromAccountId { get; set; }

    // Destination Account

    public int? ToAccountId { get; set; }

    // Navigation Properties

    public TransactionType TransactionType { get; set; } = null!;

    public Account? FromAccount { get; set; }

    public Account? ToAccount { get; set; }
}