using lybrary_system.Domain.Enums;
using lybrary_system.Domain.Models;

namespace lybrary_system.Application.Interfaces.Repository
{
    public interface IBookRepository : IBaseRepository<Book>
    {
        Task<IEnumerable<Book>> GetBooksFilteredByYear(BookFilterType filter, int year);
    }
}
