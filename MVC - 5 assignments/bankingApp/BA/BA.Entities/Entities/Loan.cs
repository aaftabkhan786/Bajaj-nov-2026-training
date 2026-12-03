namespace BA.Entities.Entities;

public class Loan : BaseEntity
{
    public decimal LoanAmount { get; set; }

    public decimal InterestRate { get; set; }

    public DateTime LoanDate { get; set; }

    public DateTime? DueDate { get; set; }

    public string LoanStatus { get; set; } = "Pending";

    // Foreign Key

    public int CustomerId { get; set; }

    // Navigation Properties

    public Customer Customer { get; set; } = null!;

    public ICollection<LoanPayment> LoanPayments { get; set; }
        = new List<LoanPayment>();
}