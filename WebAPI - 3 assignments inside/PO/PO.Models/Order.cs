namespace PO.Models;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; } = DateTime.Now;

    public string Status { get; set; } = "Pending";

    // Foreign Keys
    public int CustomerId { get; set; }
    public int EmployeeId { get; set; }
    public int? ShipperId { get; set; }

    // Navigation Properties
    public Customer Customer { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public Shipper? Shipper { get; set; }

    public ICollection<OrderDetail> OrderDetails { get; set; }
        = new List<OrderDetail>();

    // One-to-One
    public Payment? Payment { get; set; }
    public Invoice? Invoice { get; set; }
}