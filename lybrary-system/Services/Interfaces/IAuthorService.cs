using lybrary_system.Dto.Authors;
using static lybrary_system.Services.Implementation.AuthorService;

namespace lybrary_system.Services.Interfaces
{
    public interface IAuthorService
    {
        Task<IEnumerable<AuthorDto>> GetAllAsync();
        Task<AuthorDto> GetByIdAsync(Guid id);
        Task<AuthorDto> CreateAsync(CreateAuthorDto author);
        Task<bool> DeleteAsync(Guid id);
        Task<AuthorDto> UpdateAsync(UpdateAuthorDto author);
        Task<IEnumerable<AuthorDto>> GetFilterdByNameAsync(AuthorFilterType filter, string serchTerm);
        Task<IEnumerable<AuthorWithBookCountDto>> GetAuthorsWithBookCountAsync();
    }
}
