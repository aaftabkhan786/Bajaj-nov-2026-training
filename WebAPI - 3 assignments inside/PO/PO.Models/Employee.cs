namespace PO.Models;

public class Employee : Person
{
    public string Designation { get; set; } = string.Empty;

    // Navigation Property
    public ICollection<Order> Orders { get; set; }
        = new List<Order>();
}