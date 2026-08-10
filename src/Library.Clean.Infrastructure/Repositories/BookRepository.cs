using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Clean.Domain.Entities;
using Library.Clean.Domain.Repositories;
using Library.Clean.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.Clean.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryContext _context;

        public BookRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Book>> Get(int libraryId, int[] ids)
        {
            var query = _context.Books.AsQueryable().Where(b => b.LibraryId == libraryId);

            if (ids != null && ids.Any())
                query = query.Where(b => ids.Contains(b.Id));

            return await query.ToListAsync();
        }

        public async Task<Book> Add(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<Book> Update(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task<bool> Delete(Book book)
        {
            _context.Books.Remove(book);
            var count = await _context.SaveChangesAsync();
            return count > 0;
        }
    }
}
