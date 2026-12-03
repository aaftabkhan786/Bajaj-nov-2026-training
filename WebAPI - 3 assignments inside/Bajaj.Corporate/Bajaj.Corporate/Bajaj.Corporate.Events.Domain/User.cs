    using System.ComponentModel.DataAnnotations;

    namespace Bajaj.Corporate.Events.Domain;

    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100, ErrorMessage = "User Name Should Not be more than 50 Character")]
        [EmailAddress(ErrorMessage = "User Name Should be Valid Email Address!!")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100, ErrorMessage = "User Password is Required Field")]
        public string Password { get; set; } = string.Empty;

        public int RoleId { get; set; }

        public Role? Role { get; set; }

        public Employee? Employee { get; set; }

    }
