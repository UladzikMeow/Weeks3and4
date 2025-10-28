using lybrary_system.Dto.Authors;
using lybrary_system.Mapping;
using lybrary_system.Repositories.Interfaces;
using lybrary_system.Services.Interfaces;
using System.Runtime.Serialization;

namespace lybrary_system.Services.Implementation
{
    public class AuthorService(IAuthorRepository authorRepository) : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository = authorRepository;

        public async Task<AuthorDto> CreateAsync(CreateAuthorDto author)
        {
            var created = await _authorRepository.CreateAsync(AuthorMapper.FromCreateDto(author));
            return AuthorMapper.ToDto(created);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _authorRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<AuthorDto>> GetAllAsync()
        {
            return (await _authorRepository.GetAllAsync()).Select(AuthorMapper.ToDto).ToList();
        }

        public async Task<AuthorDto> GetByIdAsync(Guid id)
        {
            var author = await _authorRepository.GetByIdAsync(id);
            if (author == null)
                throw new ArgumentException($"Автора с id:{id} не существует.");
            return AuthorMapper.ToDto(author);
        }

        public async Task<AuthorDto> UpdateAsync(UpdateAuthorDto author)
        {
            var updated = await _authorRepository.UpdateAsync(AuthorMapper.FromUpdateDto(author));
            if (updated == null)
                throw new ArgumentException($"Автора с id:{author.Id} не существует.");
            return AuthorMapper.ToDto(updated);
        }

        public async Task<IEnumerable<AuthorDto>> GetFilterdByNameAsync(AuthorFilterType filter, string serchTerm)
        {
            return (await _authorRepository.GetAuthorsFilterdByNameAsync(filter, serchTerm)).Select(AuthorMapper.ToDto).ToList();
        }

        public async Task<IEnumerable<AuthorWithBookCountDto>> GetAuthorsWithBookCountAsync()
        {
            return (await _authorRepository.GetAuthorsWithBookCount()).Select(AuthorMapper.ToDto).ToList();
        }

        public enum AuthorFilterType
        {
            [EnumMember(Value = "Contains")]
            Contains,

            [EnumMember(Value = "StartsWith")]
            StartWith
        }
    }
}
