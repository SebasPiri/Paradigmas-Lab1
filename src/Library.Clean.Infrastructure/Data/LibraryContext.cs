using Library.Clean.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Clean.Infrastructure.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Library.Clean.Domain.Entities.Library> Libraries { get; set; } = null!;
    }
}
