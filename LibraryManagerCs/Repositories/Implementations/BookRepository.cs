using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Persistence;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Repositories.Implementations;

public class BookRepository : IBookRepository
{
    /**** PROPERTIES ****/
    private List<Book> Books { get; } = [];
    private JsonFileManager FileManager { get; } = new JsonFileManager();
    
    /**** METHODS ****/
    public Book GetById(string bookId)
    {
        throw new NotImplementedException();
    }

    public Book GetByIsbn(string isbn)
    {
        throw new NotImplementedException();
    }

    public List<Book> GetAll()
    {
        throw new NotImplementedException();
    }

    public void Add(Book book)
    {
        throw new NotImplementedException();
    }

    public Book Update(string bookId, BookUpdateDto bookDto)
    {
        throw new NotImplementedException();
    }
}