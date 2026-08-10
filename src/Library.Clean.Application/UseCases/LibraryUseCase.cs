using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Clean.Domain.Repositories;
using LibraryEntity = Library.Clean.Domain.Entities.Library;

namespace Library.Clean.Application.UseCases;

public class LibraryUseCase : ILibraryUseCase
{
    private readonly ILibraryRepository _libraryRepository;

    public LibraryUseCase(ILibraryRepository libraryRepository)
    {
        _libraryRepository = libraryRepository;
    }

    public async Task<IEnumerable<LibraryEntity>> GetLibraries(int[] ids)
    {
        return await _libraryRepository.Get(ids);
    }

    public async Task<LibraryEntity> AddLibrary(LibraryEntity library)
    {
        return await _libraryRepository.Add(library);
    }

    public async Task<LibraryEntity> UpdateLibrary(LibraryEntity library)
    {
        return await _libraryRepository.Update(library);
    }

    public async Task<bool> DeleteLibrary(LibraryEntity library)
    {
        return await _libraryRepository.Delete(library);
    }
}
