namespace lybrary_system.Dto.Authors
{
    public class CreateAuthorDto
    {
        public required string Name { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }
}
