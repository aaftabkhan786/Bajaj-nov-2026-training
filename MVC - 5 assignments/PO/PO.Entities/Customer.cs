using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace PO.Entities;

/// <summary>
/// Represents a customer.
/// </summary>
public class Customer : Person
{
    [Key]
    public int CustomerId { get; set; }
    
    [NotNull]
    public DateTime JoiningDate { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Order>? Orders { get; set; }

}
