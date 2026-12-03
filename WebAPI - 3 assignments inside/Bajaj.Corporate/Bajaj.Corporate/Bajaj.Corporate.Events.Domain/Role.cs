using System.ComponentModel.DataAnnotations;

namespace Bajaj.Corporate.Events.Domain;

public class Role
{
    [Key]
    public int RoleId { get; set; }

    [Required]
    [MaxLength(50, ErrorMessage = "Role Name Should Not be more than 50 Character")]
    public string RoleName{ get; set; } = string.Empty;

    [Required]
    [MaxLength(200, ErrorMessage = "Role Description is Required Field")]
    public string Description{ get; set; } = string.Empty;

    public ICollection<User>? Users { get; set; }

}
