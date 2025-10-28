namespace lybrary_system.Application.Dto.Authors
{
    public class AuthorDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }
}
