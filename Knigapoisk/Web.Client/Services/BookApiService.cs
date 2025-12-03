using System.Net.Http.Json;
using Application.Books;
using Microsoft.AspNetCore.Components.Forms;

namespace Web.Client.Services;

public class BookApiService
{
    private readonly HttpClient _http;

    public BookApiService(HttpClient http)
    {
        _http = http;
    }
    
    public async Task<List<BookDto>> GetBooksAsync() =>
        await _http.GetFromJsonAsync<List<BookDto>>("api/books") ?? new List<BookDto>();
    
    public async Task<BookDto?> GetBookByIdAsync(int id) =>
        await _http.GetFromJsonAsync<BookDto>($"api/books/{id}");
    
    public async Task<bool> AddBookAsync(string title, string description, IBrowserFile? imageFile, IBrowserFile? bookFile)
    {
        var content = new MultipartFormDataContent();

        content.Add(new StringContent(title), "Title");
        content.Add(new StringContent(description), "Description");

        if (imageFile != null)
            content.Add(new StreamContent(imageFile.OpenReadStream(10 * 1024 * 1024)), "ImageUrl", imageFile.Name);

        if (bookFile != null)
            content.Add(new StreamContent(bookFile.OpenReadStream(50 * 1024 * 1024)), "FileUrl", bookFile.Name);

        var response = await _http.PostAsync("api/books", content);

        return response.IsSuccessStatusCode;
    }
    
    public async Task<bool> UpdateBookAsync(int id, string title, string description, IBrowserFile? imageFile, IBrowserFile? bookFile)
    {
        var content = new MultipartFormDataContent();

        content.Add(new StringContent(title), "Title");
        content.Add(new StringContent(description), "Description");

        if (imageFile != null)
        {
            var imageStream = imageFile.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024);
            content.Add(new StreamContent(imageStream), "ImageUrl", imageFile.Name);
        }

        if (bookFile != null)
        {
            var fileStream = bookFile.OpenReadStream(maxAllowedSize: 50 * 1024 * 1024);
            content.Add(new StreamContent(fileStream), "FileUrl", bookFile.Name);
        }

        var response = await _http.PutAsync($"api/books/{id}", content);

        return response.IsSuccessStatusCode;
    }
    
    public async Task<bool> DeleteBookAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/books/{id}");
        return response.IsSuccessStatusCode;
    }
    
    public async Task<bool> AddRatingAsync(int bookId, decimal rating)
    {
        var response = await _http.PostAsJsonAsync($"api/books/{bookId}/rate", rating);
        return response.IsSuccessStatusCode;
    }
    
    public async Task<bool> AddCommentAsync(int bookId, string content)
    {
        var response = await _http.PostAsJsonAsync($"api/books/{bookId}/comment", content);
        return response.IsSuccessStatusCode;
    }
    
    public string GetFileUrl(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            return string.Empty;

        return $"{_http.BaseAddress}{relativePath}";
    }
}