namespace Application.Books.Dto;

public record UpdateBookDto(int Id, string Title, string Description, string? ImageUrl, string? FileUrl, decimal Rating);