namespace BA.Entities.Entities;

public class LoanPayment : BaseEntity
{
    public decimal AmountPaid { get; set; }

    public DateTime PaymentDate { get; set; }

    // Foreign Key

    public int LoanId { get; set; }

    // Navigation Property

    public Loan Loan { get; set; } = null!;
}