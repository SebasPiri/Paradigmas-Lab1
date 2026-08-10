using System.Linq;
using System.Threading.Tasks;
using Library.Clean.Application.UseCases;
using LibraryEntity = Library.Clean.Domain.Entities.Library;
using Microsoft.AspNetCore.Mvc;

namespace Library.Clean.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly ILibraryUseCase _libraryUseCase;

        public LibrariesController(ILibraryUseCase libraryUseCase)
        {
            _libraryUseCase = libraryUseCase;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libraries = await _libraryUseCase.GetLibraries(null!);
            return Ok(libraries);
        }

        [HttpGet("{libraryId}")]
        public async Task<IActionResult> Get(int libraryId)
        {
            var library = (await _libraryUseCase.GetLibraries(new[] { libraryId })).FirstOrDefault();
            if (library == null)
                return NotFound();
            return Ok(library);
        }

        [HttpPost]
        public async Task<IActionResult> Add(LibraryEntity l)
        {
            await _libraryUseCase.AddLibrary(l);
            return Ok(l);
        }

        [HttpPut("{libraryId}")]
        public async Task<IActionResult> Update(int libraryId, LibraryEntity library)
        {
            var existingLibrary = (await _libraryUseCase.GetLibraries(new[] { libraryId })).FirstOrDefault();
            if (existingLibrary == null)
                return NotFound();

            await _libraryUseCase.UpdateLibrary(library);
            return NoContent();
        }

        [HttpDelete("{libraryId}")]
        public async Task<IActionResult> Delete(int libraryId)
        {
            var existingLibrary = (await _libraryUseCase.GetLibraries(new[] { libraryId })).FirstOrDefault();
            if (existingLibrary == null)
                return NotFound();

            await _libraryUseCase.DeleteLibrary(existingLibrary);
            return NoContent();
        }
    }
}
