using System.Linq;
using System.Threading.Tasks;
using Library.VerticalSlice.Api.Domain.Entities;
using Library.VerticalSlice.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.VerticalSlice.Api.Features.Books
{
    [ApiController]
    [Route("api/libraries/{libraryId}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;

        public BooksController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int libraryId)
        {
            var libraryExists = await _context.Libraries.AnyAsync(l => l.Id == libraryId);
            if (!libraryExists)
                return NotFound();

            var books = await _context.Books.Where(b => b.LibraryId == libraryId).ToListAsync();
            return Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int libraryId, [FromBody] BookForm form)
        {
            var libraryExists = await _context.Libraries.AnyAsync(l => l.Id == libraryId);
            if (!libraryExists)
                return NotFound();

            var book = new Book
            {
                Name = form.Name,
                Category = form.Category,
                LibraryId = libraryId
            };

            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            return StatusCode(201, book);
        }
    }
}
