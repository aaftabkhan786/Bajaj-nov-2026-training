using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public abstract class Person : BaseEntity
{
    [Required(ErrorMessage = "Name is a Required Field")]
    [MaxLength(100, ErrorMessage = "Name can not exceed 100 Character") ]
    public string ContactName { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Address is a Required Field")]
    [MaxLength(300, ErrorMessage = "Address can not exceed 300 Character") ]
    public string Address{ get; set; } = string.Empty;
    
    [Required(ErrorMessage = "City is a Required Field")]
    [MaxLength(100, ErrorMessage = "City can not exceed 300 Character") ]
    public string City{ get; set; } = string.Empty;

}
