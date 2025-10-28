namespace lybrary_system.Application.Validation
{
    public interface IValidator<T>
    {
        ValidationResult Validate(T entity);
    }
}
