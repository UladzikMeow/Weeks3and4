using lybrary_system.Dto.Authors;
using lybrary_system.Dto.Books;
using lybrary_system.Models;

namespace lybrary_system.Services.Interfaces
{
    public interface IBookService
    {
        Task<IEnumerable<BookDto>> GetAllAsync();
        Task<BookDto> GetByIdAsync(Guid id);
        Task<BookDto> CreateAsync(CreateBookDto book);
        Task<bool> DeleteAsync(Guid id);
        Task<BookDto> UpdateAsync(UpdateBookDto book);
    }
}
