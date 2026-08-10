using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Clean.Domain.Entities;

namespace Library.Clean.Application.UseCases;

public interface IBookUseCase
{
    Task<IEnumerable<Book>> GetBooks(int libraryId, int[] ids);
    Task<Book> AddBook(Book book);
    Task<Book> UpdateBook(Book book);
    Task<bool> DeleteBook(Book book);
}
