using lybrary_system.Application.Dto.Books;
using lybrary_system.Domain.Models;

namespace lybrary_system.Mapping
{
    public static class BookMapper
    {
        public static Book FromCreateDto(CreateBookDto dto) =>
            new Book
            {
                Title = dto.Title,
                PublishedYear = dto.PublishedYear,
                AuthorId = dto.AuthorId,
            };

        public static Book FromUpdateDto(UpdateBookDto dto) =>
            new Book
            {
                Id = dto.Id,
                Title = dto.Title,
                PublishedYear = dto.PublishedYear,
                AuthorId = dto.AuthorId,
            };

        public static BookDto ToDto(Book book) => 
            new BookDto
            { 
                Id = book.Id,
                Title = book.Title,
                PublishedYear = book.PublishedYear,
                AuthorId = book.AuthorId,
            };
    }
}
