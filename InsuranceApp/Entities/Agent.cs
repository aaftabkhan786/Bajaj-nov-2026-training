using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Agent : BaseEntity
{
    [Required]
    [StringLength(50)]
    public string FirstName { get; set; }

    [Required]
    [StringLength(50)]
    public string LastName { get; set; }

    [Required]
    [StringLength(100)]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [StringLength(15)]
    public string PhoneNumber { get; set; }

    [Required]
    [StringLength(50)]
    public string LicenseNumber { get; set; }

    [Required]
    public DateTime JoiningDate { get; set; }

    public bool IsActive { get; set; }

    public Agent()
    {
    }

    public Agent(string firstName, string lastName, string email,
        string phoneNumber, string licenseNumber, DateTime joiningDate)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        LicenseNumber = licenseNumber;
        JoiningDate = joiningDate;
        IsActive = true;
    }
}