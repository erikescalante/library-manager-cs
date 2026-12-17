using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Helpers;

namespace LibraryManagerCs.Domain.Entities;

public class Book
{
    /**** PROPERTIES ****/
    public string Id { get; private set; } 
    public string Isbn { get; private set; }
    public string Author { get; private set; }
    public string Title { get; private set; }
    public string Genre { get; private set; }
    public string Publisher { get; private set; }
    public int PublicationYear { get; private set; }
    public DateOnly AcquisitionDate { get; private set; }
    public bool IsActive { get; private set; } = true;

    /**** CONSTRUCTORS ****/
    
    // ! Constructor to create a new book
    public Book(string isbn, string author, string genre, string title, string publisher, int publicationYear)
    {
        Id = Utils.GenerateId();
        Isbn = isbn;
        Author = author;
        Title = title;
        Genre = genre;
        Publisher = publisher;
        PublicationYear = publicationYear;
        AcquisitionDate  = DateOnly.FromDateTime(DateTime.Now);
    }
    
    // ! Constructor to 'rehydrate' from persistence (JSON file)
    internal Book(string id, string isbn, string title, string author, string publisher,
        string genre, int publicationYear, DateOnly acquisitionDate, bool isActive)
    {
        Id = id;
        Isbn = isbn;
        Title = title;
        Author = author;
        Publisher = publisher;
        Genre = genre;
        PublicationYear = publicationYear;
        AcquisitionDate = acquisitionDate;
        IsActive = isActive;
    }
    
    /**** METHODS ****/
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

    public void UpdateDetails(BookUpdateDto bookDto)
    {
        Isbn = bookDto.Isbn;
        Author = bookDto.Author;
        Title = bookDto.Title;
        Publisher = bookDto.Publisher;
        PublicationYear = bookDto.PublicationYear;
    }
}