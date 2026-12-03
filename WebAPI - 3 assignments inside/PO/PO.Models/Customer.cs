
namespace PO.Models;
public class Customer : Person
{
    public string Address { get; set; } = string.Empty;

    // Navigation Property
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}