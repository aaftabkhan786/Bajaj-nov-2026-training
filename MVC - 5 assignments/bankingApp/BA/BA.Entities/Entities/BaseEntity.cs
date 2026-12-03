namespace BA.Entities.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}