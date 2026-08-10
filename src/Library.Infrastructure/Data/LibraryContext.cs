using Library.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LibraryEntity = Library.Domain.Entities.Library;

namespace Library.Infrastructure.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        { }

        public DbSet<LibraryEntity> Libraries { get; set; }
        public DbSet<Book> Books { get; set; }
    }
}