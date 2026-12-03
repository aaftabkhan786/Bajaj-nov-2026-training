using System.ComponentModel.DataAnnotations;

namespace Entities;

public class Customer : BaseEntity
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
    public DateTime DateOfBirth { get; set; }

    [StringLength(200)]
    public string Address { get; set; }

    public bool IsActive { get; set; }

    public Customer()
    {
    }

    public Customer(string firstName, string lastName, string email,
        string phoneNumber, DateTime dateOfBirth, string address)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        DateOfBirth = dateOfBirth;
        Address = address;
        IsActive = true;
    }
}