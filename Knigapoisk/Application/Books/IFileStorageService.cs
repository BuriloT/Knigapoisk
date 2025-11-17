using Microsoft.AspNetCore.Http;

namespace Application.Books;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(IFormFile file, string folder);
    void DeleteFile(string path);
    
    string GetPhysicalPath(string relativePath);
}