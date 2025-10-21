namespace lybrary_system.Validation
{
    public interface IValidator<T>
    {
        ValidationResult Validate(T entity);
    }
}
