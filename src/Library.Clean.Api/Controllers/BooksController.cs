using System.Linq;
using System.Threading.Tasks;
using Library.Clean.Application.DTO;
using Library.Clean.Application.UseCases;
using Library.Clean.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Library.Clean.Api.Controllers
{
    [ApiController]
    [Route("api/libraries/{libraryId}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ILibraryUseCase _libraryUseCase;
        private readonly IBookUseCase _bookUseCase;

        public BooksController(IBookUseCase bookUseCase, ILibraryUseCase libraryUseCase)
        {
            _libraryUseCase = libraryUseCase;
            _bookUseCase = bookUseCase;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int libraryId)
        {
            var library = (await _libraryUseCase.GetLibraries(new[] { libraryId })).FirstOrDefault();
            if (library == null)
                return NotFound();

            var books = await _bookUseCase.GetBooks(libraryId, null!);
            return Ok(books);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int libraryId, [FromBody] BookForm form)
        {
            var library = (await _libraryUseCase.GetLibraries(new[] { libraryId })).FirstOrDefault();
            if (library == null)
                return NotFound();

            var book = new Book
            {
                Name = form.Name,
                Category = form.Category,
                LibraryId = libraryId
            };

            var addedBook = await _bookUseCase.AddBook(book);
            return StatusCode(201, addedBook);
        }
    }
}
