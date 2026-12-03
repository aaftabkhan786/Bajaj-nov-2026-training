using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace PO.Entities;

/// <summary>
/// Represents a customer order, including order dates and customer information.       
/// </summary>
public class Order : BaseEntity
{
    [Key]
    public int OrderId { get; set; }
    
    [NotNull]
    public DateTime OrderDate { get; set; }
    
    [NotNull]
    public DateTime RequiredDate { get; set; }


    public int CustomerId { get; set; }

    public Customer customer { get; set; }
    public Invoice? Invoice { get; set; }

}
