using Application.Books.Dto;

namespace Application.Books;

public record BookDto
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string? ImageUrl { get; init; }
    public string? FileUrl { get; init; }
    public decimal Rating { get; init; }
    public List<BookCommentDto> Comments { get; init; } = new();
    public List<BookRatingDto> Ratings { get; init; } = new();
}