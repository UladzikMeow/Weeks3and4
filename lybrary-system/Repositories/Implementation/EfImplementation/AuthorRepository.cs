using lybrary_system.Data;
using lybrary_system.Models;
using lybrary_system.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using static lybrary_system.Services.Implementation.AuthorService;

namespace lybrary_system.Repositories.Implementation.EfImplementation
{
    public partial class AuthorRepository(AppDbContext dbContext) : IAuthorRepository
    {
        private readonly AppDbContext _dbContext = dbContext;

        public async Task<Author> CreateAsync(Author entity)
        {
            _dbContext.Authors.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var author = await GetByIdAsync(id);
            if (author == null)
                return false;

            _dbContext.Authors.Remove(author);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Author>> GetAllAsync()
        {
            return await _dbContext.Authors.ToListAsync();
        }

        public async Task<Author?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Authors.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Author?> UpdateAsync(Author entity)
        {
            _dbContext.Authors.Update(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<Author>> GetAuthorsFilterdByNameAsync(AuthorFilterType filter, string serchTerm)
        {
            IQueryable<Author> quary = _dbContext.Authors.AsQueryable();
            if (filter == AuthorFilterType.Contains)
                quary = quary.Where(a => a.Name.Contains(serchTerm));
            else if (filter == AuthorFilterType.StartWith)
                quary = quary.Where(a => a.Name.StartsWith(serchTerm));
            else
                throw new ArgumentException("Вы ввели неподдерживаемый тип фильтра");
            return await quary.ToListAsync();
        }
        
        public async Task<IEnumerable<AuthorWithBookCountProjection>> GetAuthorsWithBookCount()
        {
            return await _dbContext.Authors.Select(a => new AuthorWithBookCountProjection(
                    a,
                    a.Books != null ? a.Books.Count() : 0
                    ))
                .ToListAsync();
        }


        public record AuthorWithBookCountProjection(
            Author Author,
            int BookCount
        );
    }
}
