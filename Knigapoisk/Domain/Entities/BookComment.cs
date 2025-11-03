namespace Domain.Entities;

public class BookComment
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string UserId { get; set; }
    public string Content { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Book Book { get; set; } = null!;
    public User User { get; set; } = null!;
}