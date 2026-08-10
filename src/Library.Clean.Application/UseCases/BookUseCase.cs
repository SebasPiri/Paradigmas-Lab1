using System.Collections.Generic;
using System.Threading.Tasks;
using Library.Clean.Domain.Entities;
using Library.Clean.Domain.Repositories;

namespace Library.Clean.Application.UseCases;

public class BookUseCase : IBookUseCase
{
    private readonly IBookRepository _bookRepository;

    public BookUseCase(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<Book>> GetBooks(int libraryId, int[] ids)
    {
        return await _bookRepository.Get(libraryId, ids);
    }

    public async Task<Book> AddBook(Book book)
    {
        return await _bookRepository.Add(book);
    }

    public async Task<Book> UpdateBook(Book book)
    {
        return await _bookRepository.Update(book);
    }

    public async Task<bool> DeleteBook(Book book)
    {
        return await _bookRepository.Delete(book);
    }
}
