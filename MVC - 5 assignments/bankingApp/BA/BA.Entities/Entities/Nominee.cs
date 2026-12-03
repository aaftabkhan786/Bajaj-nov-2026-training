namespace BA.Entities.Entities;

public class Nominee : BaseEntity
{
    public string NomineeName { get; set; } = string.Empty;

    public string Relationship { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public string Phone { get; set; } = string.Empty;

    // Foreign Key

    public int AccountId { get; set; }

    // Navigation Property

    public Account Account { get; set; } = null!;
}