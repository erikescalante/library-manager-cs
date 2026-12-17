using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Repositories.Implementations;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Services;

public class BookService
{
    /**** PROPERTIES ****/
    private IBookRepository BookRepository { get; } = new BookRepository();
    private ILoanRepository LoanRepository { get; } = new LoanRepository();

    /**** METHODS ****/
    public Book RegisterBook(Book book)
    {
        throw new NotImplementedException();
    }

    public Book UpdateBook(string bookId, BookUpdateDto book)
    {
        throw new NotImplementedException();
    }

    public Book RetireBook(string bookId)
    {
        throw new NotImplementedException();
    }
    
    public Book GetBookById(string bookId)
    {
        throw new NotImplementedException();
    }
    
    public List<Book> SearchBook(string term)
    {
        throw new NotImplementedException();
    }
    
    public List<Book> GetAllBooks()
    {
        throw new NotImplementedException();
    }

    public List<Book> GetAvailableBooks()
    {
        throw new NotImplementedException();
    }

    public List<Book> GetBorrowedBooks()
    {
        throw new NotImplementedException();
    }
}