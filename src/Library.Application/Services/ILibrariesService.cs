using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryEntity = Library.Domain.Entities.Library;

namespace Library.Application.Services;

public interface ILibrariesService
{
    Task<IEnumerable<LibraryEntity>> Get(int[] ids);
    Task<LibraryEntity> Add(LibraryEntity library);
    Task<LibraryEntity> Update(LibraryEntity library);
    Task<bool> Delete(LibraryEntity library);
}