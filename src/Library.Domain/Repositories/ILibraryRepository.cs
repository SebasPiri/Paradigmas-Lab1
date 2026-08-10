using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Domain.Entities;
using LibraryEntity = Library.Domain.Entities.Library;

namespace Library.Domain.Repositories
{
    public interface ILibraryRepository
    {
        Task<IEnumerable<LibraryEntity>> Get(int[] ids);
        Task<LibraryEntity> Add(LibraryEntity library);
        Task<LibraryEntity> Update(LibraryEntity library);
        Task<bool> Delete(LibraryEntity library);
    }
}