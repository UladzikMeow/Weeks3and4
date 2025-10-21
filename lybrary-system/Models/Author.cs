namespace lybrary_system.Models
{
    public class Author : BaseModel
    {
        public required string Name { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }
}
