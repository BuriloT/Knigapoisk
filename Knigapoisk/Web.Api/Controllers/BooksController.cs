using System.Security.Claims;
using Application.Books;
using Application.Books.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace Web.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;
    private readonly IFileStorageService _fileStorage;
    
    public BooksController(IBookService service, IFileStorageService fileStorage)
    {
        _service = service;
        _fileStorage = fileStorage;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllBooksAsync());

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _service.GetBookByIdAsync(id);
        if (book == null) return NotFound();
        return Ok(book);
    }

    [Authorize(Roles="Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] AddBookDto dto)
    {
        var id = await _service.AddBookAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [Authorize(Roles="Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromForm] UpdateBookDto dto)
    {
        var updatedDto = dto with { Id = id };
        await _service.UpdateBookAsync(updatedDto);
        return NoContent();
    }

    [Authorize(Roles="Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteBookAsync(id);
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:int}/rate")]
    public async Task<IActionResult> Rate(int id, [FromBody] decimal rating)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return Unauthorized();
        await _service.AddRatingAsync(new AddBookRatingDto(id, rating), userId);
        return Ok();
    }
    
    [Authorize]
    [HttpPost("{id:int}/comment")]
    public async Task<IActionResult> Comment(int id, [FromBody] string content)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return Unauthorized();
        await _service.AddCommentAsync(new AddBookCommentDto(id, content), userId);
        return Ok();
    }
    
    [AllowAnonymous]
    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id)
    {
        var book = await _service.GetBookByIdAsync(id);
        if (book == null) return NotFound();

        var relative = book.FileUrl;
        if (string.IsNullOrWhiteSpace(relative))
            return NotFound();

        var physical = _fileStorage.GetPhysicalPath(relative);
        if (!System.IO.File.Exists(physical))
            return NotFound();
        
        var provider = new FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(physical, out var contentType))
            contentType = "application/octet-stream";

        var fileName = Path.GetFileName(physical);
        var stream = System.IO.File.OpenRead(physical);
        
        return File(stream, contentType, fileName);
    }
}