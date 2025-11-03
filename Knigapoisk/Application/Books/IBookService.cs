using Application.Books.Dto;


namespace Application.Books;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllBooksAsync();
    Task<BookDto?> GetBookByIdAsync(int id);
    Task<int> AddBookAsync(AddBookDto dto);
    Task UpdateBookAsync(UpdateBookDto dto);
    Task DeleteBookAsync(int id);
    
    Task AddRatingAsync(AddBookRatingDto dto, string userId);
    Task AddCommentAsync(AddBookCommentDto dto, string userId);
}