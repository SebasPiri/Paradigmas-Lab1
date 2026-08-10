using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Library.Clean.Domain.Entities;
using Library.Clean.Domain.Repositories;
using Library.Clean.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using LibraryEntity = Library.Clean.Domain.Entities.Library;

namespace Library.Clean.Infrastructure.Repositories
{
    public class LibraryRepository : ILibraryRepository
    {
        private readonly LibraryContext _context;

        public LibraryRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LibraryEntity>> Get(int[] ids)
        {
            var query = _context.Libraries.AsQueryable();

            if (ids != null && ids.Any())
                query = query.Where(x => ids.Contains(x.Id));

            return await query.ToListAsync();
        }

        public async Task<LibraryEntity> Add(LibraryEntity library)
        {
            await _context.Libraries.AddAsync(library);
            await _context.SaveChangesAsync();
            return library;
        }

        public async Task<LibraryEntity> Update(LibraryEntity library)
        {
            var projectForChanges = await _context.Libraries.SingleAsync(x => x.Id == library.Id);
            projectForChanges.Name = library.Name;
            projectForChanges.Location = library.Location;

            _context.Libraries.Update(projectForChanges);
            await _context.SaveChangesAsync();
            return library;
        }

        public async Task<bool> Delete(LibraryEntity library)
        {
            _context.Libraries.Remove(library);
            var count = await _context.SaveChangesAsync();
            return count > 0;
        }
    }
}
