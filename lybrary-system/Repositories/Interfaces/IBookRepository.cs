using lybrary_system.Models;
using static lybrary_system.Services.Implementation.BookService;

namespace lybrary_system.Repositories.Interfaces
{
    public interface IBookRepository : IBaseRepository<Book>
    {
        Task<IEnumerable<Book>> GetBooksFilteredByYear(BookFilterType filter, int year);
    }
}
