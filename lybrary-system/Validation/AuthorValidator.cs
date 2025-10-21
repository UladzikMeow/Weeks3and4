using lybrary_system.Dto.Authors;
using lybrary_system.Models;

namespace lybrary_system.Validation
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
