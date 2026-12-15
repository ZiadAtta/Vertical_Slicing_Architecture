using System.ComponentModel.DataAnnotations;

public abstract class BaseEntity<TKey>
    where TKey : notnull
{
    [Key]
    public TKey Id { get; set; } = default!;

    public bool Deleted { get; set; } = false;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedDate { get; set; }

    public DateTime? DeletedDate { get; set; }
}