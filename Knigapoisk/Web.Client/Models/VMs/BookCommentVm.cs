namespace Web.Client.Models;

public class BookCommentVm
{
    public string UserId { get; set; } = default!;
    public string Content { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}