namespace Domain.Entities;

public class Book
{
    public int Id { get; set; }
    
    public string Title { get; set; }
    
    public string Description { get; set; }
    
    public string? ImageUrl { get; set; }
    
    public string? FileUrl { get; set; }
    
    public decimal Rating { get; set; }
    
    public ICollection<BookComment> Comments { get; set; } = new List<BookComment>();
    public ICollection<BookRating> Ratings { get; set; } = new List<BookRating>();
}