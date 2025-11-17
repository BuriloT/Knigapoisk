using Microsoft.AspNetCore.Http;

namespace Application.Books.Dto;

public record AddBookDto(string Title, string Description, IFormFile? ImageUrl, IFormFile? FileUrl, decimal Rating = 0m);