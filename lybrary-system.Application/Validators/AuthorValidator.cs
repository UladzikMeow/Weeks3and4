using lybrary_system.Application.Dto.Authors;

namespace lybrary_system.Application.Validation
{
    public class AuthorValidator : IValidator<CreateAuthorDto>
    {
        public ValidationResult Validate(CreateAuthorDto author)
        {
            var result = new ValidationResult();
            if (string.IsNullOrWhiteSpace(author.Name))
                result.AddError("У автора должно быть имя");
            return result;
        }
    }
}
