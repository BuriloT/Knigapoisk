using System.Security.Claims;
using Application.Books;
using Application.Books.Dto;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Web.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;
    
    public BooksController(IBookService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _service.GetAllBooksAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _service.GetBookByIdAsync(id);
        if (book == null) return NotFound();
        return Ok(book);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] AddBookDto dto)
    {
        var id = await _service.AddBookAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id }, null);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateBookDto dto)
    {
        var updatedDto = dto with { Id = id };
        await _service.UpdateBookAsync(updatedDto);
        return NoContent();
    }

    [Authorize]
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
}