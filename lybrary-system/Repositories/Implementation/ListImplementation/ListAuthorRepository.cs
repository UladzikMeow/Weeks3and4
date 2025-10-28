using lybrary_system.Models;
using lybrary_system.Repositories.Implementation.EfImplementation;
using lybrary_system.Repositories.Interfaces;
using lybrary_system.Services.Implementation;

namespace lybrary_system.Repositories.Implementation.ListImplementation
{
    public class ListAuthorRepository : IAuthorRepository
    {
        private readonly List<Author> _authors = new List<Author>();
        
        public Task<IEnumerable<Author>> GetAllAsync()
        {
            return Task.FromResult(_authors.AsEnumerable());
        }

        public Task<Author?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(_authors.FirstOrDefault(a =>  a.Id == id));
        }

        public Task<Author> CreateAsync(Author author)
        {
            author.Id = Guid.NewGuid();
            _authors.Add(author);
            return Task.FromResult(author);
        }

        public Task<bool> DeleteAsync(Guid id)
        {
            var existing = _authors.FirstOrDefault(a => a.Id == id);
            if(existing == null)
                return Task.FromResult(false);
            _authors.Remove(existing);
            return Task.FromResult(true);
        }

        public Task<Author?> UpdateAsync(Author author)
        {
            var existing = _authors.FirstOrDefault(a => a.Id == author.Id);
            if(existing == null)
                return Task.FromResult<Author?>(null);
            existing.Name = author.Name;
            existing.DateOfBirth = author.DateOfBirth;
            return Task.FromResult(existing);
        }

        public Task<IEnumerable<Author>> GetAuthorsFilterdByNameAsync(AuthorService.AuthorFilterType filter, string serchTerm)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<AuthorRepository.AuthorWithBookCountProjection>> GetAuthorsWithBookCount()
        {
            throw new NotImplementedException();
        }
    }
}
