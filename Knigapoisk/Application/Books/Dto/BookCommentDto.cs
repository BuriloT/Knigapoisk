namespace Application.Books.Dto;

public record BookCommentDto(string UserId, string Content, DateTime CreatedAt);