using lybrary_system.Domain.Models;

namespace lybrary_system.Infrastructure.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Authors.Any())
                return;

            var authors = new List<Author>
            {
                 new Author
                {
                    Id = Guid.NewGuid(),
                    Name = "Лев Толстой",
                    DateOfBirth = new DateOnly(1828, 9, 9),
                    Books = new List<Book>
                    {
                        new Book { Id = Guid.NewGuid(), Title = "Война и мир", PublishedYear = new DateOnly(1869, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "Анна Каренина", PublishedYear = new DateOnly(1877, 1, 1) }
                    }
                },
                new Author
                {
                    Id = Guid.NewGuid(),
                    Name = "Фёдор Достоевский",
                    DateOfBirth = new DateOnly(1821, 11, 11),
                    Books = new List<Book>
                    {
                        new Book { Id = Guid.NewGuid(), Title = "Преступление и наказание", PublishedYear = new DateOnly(1866, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "Идиот", PublishedYear = new DateOnly(1869, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "Бесы", PublishedYear = new DateOnly(1872, 1, 1) }
                    }
                },
                new Author
                {
                    Id = Guid.NewGuid(),
                    Name = "Александр Пушкин",
                    DateOfBirth = new DateOnly(1799, 6, 6),
                    Books = new List<Book>
                    {
                        new Book { Id = Guid.NewGuid(), Title = "Евгений Онегин", PublishedYear = new DateOnly(1833, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "Капитанская дочка", PublishedYear = new DateOnly(1836, 1, 1) }
                    }
                },
                new Author
                {
                    Id = Guid.NewGuid(),
                    Name = "Николай Гоголь",
                    DateOfBirth = new DateOnly(1809, 3, 31),
                    Books = new List<Book>
                    {
                        new Book { Id = Guid.NewGuid(), Title = "Мёртвые души", PublishedYear = new DateOnly(1842, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "Ревизор", PublishedYear = new DateOnly(1836, 1, 1) }
                    }
                },
                new Author
                {
                    Id = Guid.NewGuid(),
                    Name = "Иван Тургенев",
                    DateOfBirth = new DateOnly(1818, 11, 9),
                    Books = new List<Book>
                    {
                        new Book { Id = Guid.NewGuid(), Title = "Отцы и дети", PublishedYear = new DateOnly(1862, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "Дворянское гнездо", PublishedYear = new DateOnly(1859, 1, 1) }
                    }
                },
                new Author
                {
                    Id = Guid.NewGuid(),
                    Name = "Максим Горький",
                    DateOfBirth = new DateOnly(1868, 3, 28),
                    Books = new List<Book>
                    {
                        new Book { Id = Guid.NewGuid(), Title = "Мать", PublishedYear = new DateOnly(1906, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "На дне", PublishedYear = new DateOnly(1902, 1, 1) }
                    }
                },
                new Author
                {
                    Id = Guid.NewGuid(),
                    Name = "Антон Чехов",
                    DateOfBirth = new DateOnly(1860, 1, 29),
                    Books = new List<Book>
                    {
                        new Book { Id = Guid.NewGuid(), Title = "Вишнёвый сад", PublishedYear = new DateOnly(1904, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "Чайка", PublishedYear = new DateOnly(1896, 1, 1) },
                        new Book { Id = Guid.NewGuid(), Title = "Палата №6", PublishedYear = new DateOnly(1892, 1, 1) }
                    }
                }
            };

            context.Authors.AddRange(authors);
            context.SaveChanges();
        }
    }
}
