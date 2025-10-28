using lybrary_system.Application.Projection;
using lybrary_system.Domain.Enums;
using lybrary_system.Domain.Models;

namespace lybrary_system.Application.Interfaces.Repository
{
    public interface IAuthorRepository : IBaseRepository<Author>
    {
        Task<IEnumerable<Author>> GetAuthorsFilterdByNameAsync(AuthorFilterType filter, string serchTerm);
        Task<IEnumerable<AuthorWithBookCountProjection>> GetAuthorsWithBookCount();
    }
}
