namespace Web.Client.Models;

public class BookVm
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string? ImageUrl { get; set; }
    public string? FileUrl { get; set; }
    public decimal Rating { get; set; }
    public List<BookCommentVm> Comments { get; set; } = new();
}
