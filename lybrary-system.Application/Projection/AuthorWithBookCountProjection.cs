using lybrary_system.Domain.Models;

namespace lybrary_system.Application.Projection
{
    public record AuthorWithBookCountProjection(
        Author Author,
        int BookCount
    );
}
