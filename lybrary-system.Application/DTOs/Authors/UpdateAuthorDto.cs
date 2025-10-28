namespace lybrary_system.Application.Dto.Authors
{
    public class UpdateAuthorDto
    {
        public required Guid Id { get; set; }
        public required string Name { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }
}
