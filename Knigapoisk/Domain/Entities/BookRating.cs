namespace Domain.Entities;

public class BookRating
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string UserId { get; set; }
    public decimal Rating { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Book Book { get; set; } = null!;
    public User User { get; set; } = null!;
}