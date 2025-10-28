using lybrary_system.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace lybrary_system.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        #region DbSets
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        #endregion

        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options) 
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Author>()
                .HasMany(a => a.Books)
                .WithOne(b => b.Author);
        }
    }
}
