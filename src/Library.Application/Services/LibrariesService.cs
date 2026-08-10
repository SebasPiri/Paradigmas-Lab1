using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Domain.Repositories;
using LibraryEntity = Library.Domain.Entities.Library;

namespace Library.Application.Services;

public class LibrariesService : ILibrariesService
{
    private readonly ILibraryRepository _libraryRepository;

    public LibrariesService(ILibraryRepository libraryRepository)
    {
        _libraryRepository = libraryRepository;
    }

    public async Task<IEnumerable<LibraryEntity>> Get(int[] ids)
    {
        return await _libraryRepository.Get(ids);
    }

    public async Task<LibraryEntity> Add(LibraryEntity library)
    {
        return await _libraryRepository.Add(library);
    }

    public async Task<LibraryEntity> Update(LibraryEntity library)
    {
        return await _libraryRepository.Update(library);
    }

    public async Task<bool> Delete(LibraryEntity library)
    {
        return await _libraryRepository.Delete(library);
    }
}