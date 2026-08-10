using System.Threading.Tasks;
using Library.VerticalSlice.Api.Domain.Entities;
using Library.VerticalSlice.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.VerticalSlice.Api.Features.Libraries
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly LibraryContext _context;

        public LibrariesController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libraries = await _context.Libraries.ToListAsync();
            return Ok(libraries);
        }

        [HttpGet("{libraryId}")]
        public async Task<IActionResult> Get(int libraryId)
        {
            var library = await _context.Libraries.FirstOrDefaultAsync(x => x.Id == libraryId);
            if (library == null)
                return NotFound();
            return Ok(library);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Domain.Entities.Library l)
        {
            await _context.Libraries.AddAsync(l);
            await _context.SaveChangesAsync();
            return Ok(l);
        }

        [HttpPut("{libraryId}")]
        public async Task<IActionResult> Update(int libraryId, Domain.Entities.Library library)
        {
            var existingLibrary = await _context.Libraries.SingleOrDefaultAsync(x => x.Id == libraryId);
            if (existingLibrary == null)
                return NotFound();

            existingLibrary.Name = library.Name;
            existingLibrary.Location = library.Location;
            _context.Libraries.Update(existingLibrary);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{libraryId}")]
        public async Task<IActionResult> Delete(int libraryId)
        {
            var existingLibrary = await _context.Libraries.SingleOrDefaultAsync(x => x.Id == libraryId);
            if (existingLibrary == null)
                return NotFound();

            _context.Libraries.Remove(existingLibrary);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
