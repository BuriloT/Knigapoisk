using Microsoft.AspNetCore.Http;

namespace Application.Books.Dto;

public record UpdateBookDto(int Id, string Title, string Description, IFormFile? ImageUrl, IFormFile? FileUrl, decimal Rating);