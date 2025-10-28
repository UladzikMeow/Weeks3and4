using lybrary_system.Dto.Books;
using static lybrary_system.Services.Implementation.BookService;

namespace lybrary_system.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<BookDto> GetByIdAsync(Guid id);
        Task<BookDto> CreateAsync(CreateBookDto book);
        Task<bool> DeleteAsync(Guid id);
        Task<BookDto> UpdateAsync(UpdateBookDto book);
        Task<IEnumerable<BookDto>> GetFilteredByYear(BookFilterType filter, int year);
    }
}
