using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public abstract class BaseEntity
{
    [Key]
    public int Id { get; set; }

    public string CreatedBy { get; set; } = "Admin";

    public DateTime CreatedOn { get; set; } = DateTime.Now;
}