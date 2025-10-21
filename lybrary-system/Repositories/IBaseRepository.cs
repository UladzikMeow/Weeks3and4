namespace lybrary_system.Repositories
{
    public interface IBaseRepository<T>
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(Guid id);
        Task<T> CreateAsync(T entity);
        Task<bool> DeleteAsync(Guid id);
        Task<T?> UpdateAsync(T entity);
    }
}
