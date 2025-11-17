using Application.Books;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _env;

    public FileStorageService(IWebHostEnvironment env)
    {
        _env = env ?? throw new ArgumentNullException(nameof(env));
    }

    public async Task<string> SaveFileAsync(IFormFile file, string folder)
    {
        string uploads = Path.Combine(_env.WebRootPath ?? throw new InvalidOperationException("WebRootPath is null"), folder);

        if (!Directory.Exists(uploads))
            Directory.CreateDirectory(uploads);

        string filename = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        string filePath = Path.Combine(uploads, filename);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        
        return Path.Combine(folder, filename).Replace("\\", "/");
    }

    public void DeleteFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;

        var fullPath = Path.Combine(_env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), path);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
    
    public string GetPhysicalPath(string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
            throw new ArgumentNullException(nameof(relativePath));

        var root = _env.WebRootPath ?? throw new InvalidOperationException("WebRootPath is null");
        relativePath = relativePath.TrimStart('/', '\\');
        return Path.Combine(root, relativePath);
    }
}