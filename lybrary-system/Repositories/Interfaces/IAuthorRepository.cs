using lybrary_system.Models;
using static lybrary_system.Repositories.Implementation.EfImplementation.AuthorRepository;
using static lybrary_system.Services.Implementation.AuthorService;

namespace lybrary_system.Repositories.Interfaces
{
    public interface IAuthorRepository : IBaseRepository<Author>
    {
        Task<IEnumerable<Author>> GetAuthorsFilterdByNameAsync(AuthorFilterType filter, string serchTerm);
        Task<IEnumerable<AuthorWithBookCountProjection>> GetAuthorsWithBookCount();
    }
}
