using Library.VerticalSlice.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.VerticalSlice.Api.Infrastructure.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; } = null!;
        public DbSet<Domain.Entities.Library> Libraries { get; set; } = null!;
    }
}
