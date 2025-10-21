using lybrary_system.Dto.Authors;
using lybrary_system.Models;

namespace lybrary_system.Mapping
{
    public static class AuthorMapper
    {
        public static Author FromCreateDto(CreateAuthorDto dto) =>
            new Author
            {
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth,
            };

        public static Author FromUpdateDto(UpdateAuthorDto dto) =>
            new Author
            {
                Id = dto.Id,
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth,
            };

        public static AuthorDto ToDto(Author author) =>
            new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                DateOfBirth = author.DateOfBirth,
            };
    }
}
