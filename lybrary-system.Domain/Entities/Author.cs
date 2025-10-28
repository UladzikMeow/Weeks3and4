namespace lybrary_system.Domain.Models
{
    public class Author : BaseModel
    {
        public required string Name { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public ICollection<Book>? Books { get; set; }
    }
}
