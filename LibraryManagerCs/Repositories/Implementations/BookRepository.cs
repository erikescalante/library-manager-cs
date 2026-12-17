using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Persistence;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Repositories.Implementations;

public class BookRepository : IBookRepository
{
    /**** PROPERTIES ****/
    private readonly JsonFileManager _fileManager;
    private readonly string _filePath;
    private readonly List<Book> _books; 
    
    /**** PRIVATE DTO FOR JSON ****/
    private record BookStorageDto(
        string Id,
        string Isbn,
        string Title,
        string Author,
        string Publisher,
        string Genre,
        int PublicationYear,
        DateOnly AcquisitionDate,
        bool IsActive
    );
    
    /**** CONSTRUCTOR ****/
    public BookRepository(JsonFileManager fileManager, string filePath)
    {
        _fileManager = fileManager;
        _filePath = filePath;
        _books = Load();
    }
    
    /**** METHODS ****/
    private List<Book> Load()
    {
        List<BookStorageDto> dtos = _fileManager.ReadFile<BookStorageDto>(_filePath);
        return dtos.Select(ToDomain).ToList();
    }

    private void SaveChanges()
    {
        List<BookStorageDto> dtos = _books.Select(ToStorageDto).ToList();
        _fileManager.WriteFile(_filePath, dtos);
    }

    private static Book ToDomain(BookStorageDto dto) =>
        new (dto.Id, dto.Isbn, dto.Title, dto.Author, dto.Publisher,
            dto.Genre, dto.PublicationYear, dto.AcquisitionDate, dto.IsActive);

    private static BookStorageDto ToStorageDto(Book b) =>
        new(b.Id, b.Isbn, b.Title, b.Author, b.Publisher,
            b.Genre, b.PublicationYear, b.AcquisitionDate, b.IsActive);
    
    public void Add(Book book)
    {
        throw new NotImplementedException();
    }

    public Book Update(string bookId, BookUpdateDto bookDto)
    {
        throw new NotImplementedException();
    }
    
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
}