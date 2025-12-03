using Application.Books;
using Application.Books.Dto;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class BookService : IBookService
{
    private readonly ApplicationDbContext _context;
    private readonly IFileStorageService _fileStorage;
    
    public BookService(ApplicationDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        return await _context.Books
            .AsNoTracking()
            .Include(x => x.Ratings)
            .Include(x => x.Comments)
                .ThenInclude(c => c.User)
            .Select(x => new BookDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                FileUrl = x.FileUrl,
                Rating = x.Rating,
                Ratings = x.Ratings
                    .Select(r => new BookRatingDto(r.UserId, r.Rating))
                    .ToList(),
                Comments = x.Comments
                    .Select(c => new BookCommentDto(
                        c.UserId,
                        c.User.UserName,
                        c.Content,
                        c.CreatedAt
                    )).ToList()
            })
            .ToListAsync();
    }

    public async Task<BookDto?> GetBookByIdAsync(int bookId)
    {
        var x = await _context.Books
            .AsNoTracking()
            .Include(x => x.Ratings)
            .Include(x => x.Comments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(x => x.Id == bookId);

        return x is null
            ? null
            : new BookDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                ImageUrl = x.ImageUrl,
                FileUrl = x.FileUrl,
                Rating = x.Rating,
                Ratings = x.Ratings
                    .Select(r => new BookRatingDto(r.UserId, r.Rating))
                    .ToList(),
                Comments = x.Comments
                    .Select(c => new BookCommentDto(
                        c.UserId,
                        c.User.UserName,
                        c.Content,
                        c.CreatedAt
                    )).ToList()
            };
    }

    public async Task<int> AddBookAsync(AddBookDto dto)
    {
        var entity = new Book
        {
            Title = dto.Title,
            Description = dto.Description,
            Rating = dto.Rating
        };
        
        if (dto.ImageUrl != null)
            entity.ImageUrl = await _fileStorage.SaveFileAsync(dto.ImageUrl, "images");
        
        if (dto.FileUrl != null)
            entity.FileUrl = await _fileStorage.SaveFileAsync(dto.FileUrl, "books");
        
        _context.Books.Add(entity);
        await _context.SaveChangesAsync();
        return entity.Id;
    }

    public async Task UpdateBookAsync(UpdateBookDto dto)
    {
        var entity = await _context.Books.FindAsync(new object[] { dto.Id });
        if (entity is null) throw new KeyNotFoundException("Book not found");
        
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        
        if (dto.ImageUrl != null)
        {
            if (!string.IsNullOrWhiteSpace(entity.ImageUrl))
                _fileStorage.DeleteFile(entity.ImageUrl);

            entity.ImageUrl = await _fileStorage.SaveFileAsync(dto.ImageUrl, "images");
        }
        
        if (dto.FileUrl != null)
        {
            if (!string.IsNullOrWhiteSpace(entity.FileUrl))
                _fileStorage.DeleteFile(entity.FileUrl);

            entity.FileUrl = await _fileStorage.SaveFileAsync(dto.FileUrl, "books");
        }
        
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBookAsync(int id)
    {
        var entity = await _context.Books.FindAsync(new object[] { id });
        if (entity is null) throw new KeyNotFoundException("Book not found");
        _context.Books.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task AddRatingAsync(AddBookRatingDto dto, string userId)
    {
        var book = await _context.Books
                       .Include(b => b.Ratings)
                       .FirstOrDefaultAsync(b => b.Id == dto.BookId)
                   ?? throw new KeyNotFoundException("Book not found");
        
        var existingRating = book.Ratings.FirstOrDefault(r => r.UserId == userId);

        if (existingRating != null)
        {
            existingRating.Rating = dto.Rating;
        }
        else
        {
            var newRating = new BookRating
            {
                BookId = dto.BookId,
                UserId = userId,
                Rating = dto.Rating
            };

            book.Ratings.Add(newRating);
        }

        await _context.SaveChangesAsync();
        
        book.Rating = await _context.BookRatings
            .Where(r => r.BookId == dto.BookId)
            .AverageAsync(r => r.Rating);

        await _context.SaveChangesAsync();
    }

    public async Task AddCommentAsync(AddBookCommentDto dto, string userId)
    {
        var book = await _context.Books
                       .Include(b => b.Ratings)
                       .FirstOrDefaultAsync(b => b.Id == dto.BookId)
                   ?? throw new KeyNotFoundException("Book not found");

        var comment = new BookComment
        {
            BookId = dto.BookId,
            UserId = userId,
            Content = dto.Content,
        };
        
        _context.BookComments.Add(comment);
        await _context.SaveChangesAsync();
    }
}