namespace lybrary_system.Application.Dto.Books
{
    public class BookDto
    {
        public required Guid Id { get; set; }
        public required string Title { get; set; }
        public DateOnly? PublishedYear { get; set; }
        public Guid? AuthorId { get; set; }
    }
}
