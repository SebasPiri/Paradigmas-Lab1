using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryEntity = Library.Clean.Domain.Entities.Library;

namespace Library.Clean.Application.UseCases;

public interface ILibraryUseCase
{
    Task<IEnumerable<LibraryEntity>> GetLibraries(int[] ids);
    Task<LibraryEntity> AddLibrary(LibraryEntity library);
    Task<LibraryEntity> UpdateLibrary(LibraryEntity library);
    Task<bool> DeleteLibrary(LibraryEntity library);
}
