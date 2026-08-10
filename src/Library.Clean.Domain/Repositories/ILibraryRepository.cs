using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryEntity = Library.Clean.Domain.Entities.Library;

namespace Library.Clean.Domain.Repositories
{
    public interface ILibraryRepository
    {
        Task<IEnumerable<LibraryEntity>> Get(int[] ids);
        Task<LibraryEntity> Add(LibraryEntity library);
        Task<LibraryEntity> Update(LibraryEntity library);
        Task<bool> Delete(LibraryEntity library);
    }
}
