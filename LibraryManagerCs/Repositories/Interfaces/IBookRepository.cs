using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;

namespace LibraryManagerCs.Repositories.Interfaces;

public interface IBookRepository
{
    public Book? GetById(string bookId);
    public Book? GetByIsbn(string isbn);
    public List<Book> GetAll();
    public bool Exists(string bookId);
    public bool ExistsByIsbn(string isbn);
    public void Add(Book book);
    public void Update(string bookId, BookUpdateDto bookDto);
}