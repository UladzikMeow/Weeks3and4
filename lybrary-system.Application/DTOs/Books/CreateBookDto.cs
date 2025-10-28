namespace lybrary_system.Application.Dto.Books
{
    public class CreateBookDto
    {
        public required string Title { get; set; }
        public DateOnly? PublishedYear { get; set; }
        public Guid? AuthorId { get; set; }
    }
}
