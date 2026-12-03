namespace BA.Entities.Entities;

public class Card : BaseEntity
{
    public string LastFourDigits { get; set; } = string.Empty;

    public string CardType { get; set; } = string.Empty;

    public DateTime ExpiryDate { get; set; }

    public string CardToken { get; set; } = string.Empty;

    public string Status { get; set; } = "Active";

    // Foreign Key

    public int AccountId { get; set; }

    // Navigation Property

    public Account Account { get; set; } = null!;
}