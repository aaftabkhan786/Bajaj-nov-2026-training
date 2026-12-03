namespace BA.Entities.Entities;

public class Employee : Person
{
    public string EmployeeCode { get; set; } = string.Empty;

    public decimal Salary { get; set; }

    public int BranchId { get; set; }

    // Navigation Property
    public Branch Branch { get; set; } = null!;
}