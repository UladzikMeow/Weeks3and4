using lybrary_system.Models;
using lybrary_system.Repositories.Interfaces;
using lybrary_system.Services.Implementation;

namespace lybrary_system.Repositories.Implementation.ListImplementation
{
    public class ListBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new List<Book>();

        public Task<IEnumerable<Book>> GetAllAsync()
        {
            return Task.FromResult(_books.AsEnumerable());
        }

        public Task<Book?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(_books.FirstOrDefault(u => u.Id == id));
        }

        public Task<Book> CreateAsync(Book book)
        {
            book.Id = Guid.NewGuid();
            _books.Add(book);
            return Task.FromResult(book);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null)
                return Task.FromResult(false);

            _books.Remove(existing);
            return Task.FromResult(true);
        }

        public Task<Book?> UpdateAsync(Book book)
        {
            var existing = _books.FirstOrDefault(b => b.Id == book.Id);
            if (existing == null)
                return Task.FromResult<Book?>(null);
            
            existing.Title = book.Title;
            existing.AuthorId = book.AuthorId;
            existing.PublishedYear = book.PublishedYear;
            return Task.FromResult(existing);
        }

        public Task<IEnumerable<Book>> GetBooksFilteredByYear(BookService.BookFilterType filter, int year)
        {
            throw new NotImplementedException();
        }
    }
}
