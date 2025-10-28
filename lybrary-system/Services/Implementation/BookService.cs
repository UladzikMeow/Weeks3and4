using lybrary_system.Dto.Books;
using lybrary_system.Mapping;
using lybrary_system.Repositories.Interfaces;
using lybrary_system.Services.Interfaces;

namespace lybrary_system.Services.Implementation
{
    public class BookService(IBookRepository bookRepository) : IBookService
    {
        private readonly IBookRepository _bookRepository = bookRepository;

        public async Task<BookDto> CreateAsync(CreateBookDto book)
        {
            var created = await _bookRepository.CreateAsync(BookMapper.FromCreateDto(book));
            return BookMapper.ToDto(created);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _bookRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<BookDto>> GetAllAsync()
        {
            return (await _bookRepository.GetAllAsync()).Select(BookMapper.ToDto).ToList();
        }

        public async Task<BookDto> GetByIdAsync(Guid id)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book == null)
                throw new ArgumentException($"Книги с id:{id} не существует.");
            return BookMapper.ToDto(book);
        }

        public async Task<BookDto> UpdateAsync(UpdateBookDto book)
        {
            var updated = await _bookRepository.UpdateAsync(BookMapper.FromUpdateDto(book));
            if (updated == null)
                throw new ArgumentException($"Книги с id:{book.Id} не существует.");
            return BookMapper.ToDto(updated);
        }

        public async Task<IEnumerable<BookDto>> GetFilteredByYear(BookFilterType filter, int year)
        {
            return (await _bookRepository.GetBooksFilteredByYear(filter, year)).Select(BookMapper.ToDto).ToList();
        }

        public enum BookFilterType
        {
            eq,
            ne,
            gt,
            ge,
            lt,
            le
        }
    }
}
