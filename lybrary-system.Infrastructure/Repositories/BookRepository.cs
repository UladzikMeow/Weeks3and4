using lybrary_system.Application.Interfaces.Repository;
using lybrary_system.Infrastructure.Data;
using lybrary_system.Domain.Enums;
using lybrary_system.Domain.Models;
using Microsoft.EntityFrameworkCore;


namespace lybrary_system.Repositories.Implementation.EfImplementation
{
    public class BookRepository(AppDbContext dbContext) : IBookRepository
    {
        private readonly AppDbContext _dbContext = dbContext;
        public async Task<Book> CreateAsync(Book entity)
        {
            _dbContext.Books.Add(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var book = await GetByIdAsync(id);
            if (book == null)
                return false;
            _dbContext.Books.Remove(book);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _dbContext.Books.ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Books.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Book?> UpdateAsync(Book entity)
        {
            _dbContext.Books.Update(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<Book>> GetBooksFilteredByYear(BookFilterType filter, int year)
        {
            IQueryable<Book> quary = _dbContext.Books.AsQueryable();
            switch(filter)
            {
                case BookFilterType.eq: quary = quary.Where(b => b.PublishedYear.HasValue && 
                                                                b.PublishedYear.Value.Year == year); break;
                case BookFilterType.ne: quary = quary.Where(b => b.PublishedYear.HasValue && 
                                                                b.PublishedYear.Value.Year != year); break;
                case BookFilterType.gt: quary = quary.Where(b => b.PublishedYear.HasValue && 
                                                                b.PublishedYear.Value.Year > year); break;
                case BookFilterType.ge: quary = quary.Where(b => b.PublishedYear.HasValue && 
                                                                b.PublishedYear.Value.Year >= year); break;
                case BookFilterType.lt: quary = quary.Where(b => b.PublishedYear.HasValue && 
                                                                b.PublishedYear.Value.Year < year); break;
                case BookFilterType.le: quary = quary.Where(b => b.PublishedYear.HasValue && 
                                                                b.PublishedYear.Value.Year <= year); break;
                default: throw new ArgumentException("Данный тип фильтра не поддерживается.");
            }
            return await quary.ToListAsync();
        }

        
    }
}
