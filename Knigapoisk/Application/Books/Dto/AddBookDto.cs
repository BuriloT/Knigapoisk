namespace Application.Books.Dto;

public record AddBookDto(string Title, string Description, string? ImageUrl, string? FileUrl, decimal Rating = 0m);