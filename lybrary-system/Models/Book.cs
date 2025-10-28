namespace lybrary_system.Models
{
    public class Book : BaseModel
    {
        public required string Title { get; set; }
        public DateOnly? PublishedYear { get; set; }
        public Guid? AuthorId { get; set; }
        public Author? Author { get; set; }
    }
}
