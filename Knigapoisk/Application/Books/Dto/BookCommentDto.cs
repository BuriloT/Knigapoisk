namespace Application.Books.Dto;

public record BookCommentDto(string UserId, string UserName, string Content, DateTime CreatedAt);