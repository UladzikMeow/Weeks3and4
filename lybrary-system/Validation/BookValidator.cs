using lybrary_system.Dto.Books;
using lybrary_system.Models;

namespace lybrary_system.Validation
{
    public class BookValidator : IValidator<CreateBookDto>
    {
        public ValidationResult Validate(CreateBookDto book)
        {
            var result = new ValidationResult();
            if (string.IsNullOrWhiteSpace(book.Title))
                result.AddError("Название не должно быть пустым");
            return result;
        }
    }
}
