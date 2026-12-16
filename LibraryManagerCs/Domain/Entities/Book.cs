using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Helpers;

namespace LibraryManagerCs.Domain.Entities;

public class Book
{
    // Properties
    public string? Id { get; private set; } 
    public string? Isbn { get; private set; }
    public string? Author { get; private set; }
    public string? Title { get; private set; }
    public string? Publisher { get; private set; }
    public int PublicationYear { get; private set; }
    public DateOnly AcquisitionDate { get; private set; }
    public bool IsActive { get; private set; } = true;

    // Constructors
    public Book(string isbn, string title, string author, string publisher, int publicationYear)
    {
        Id = Utils.GenerateId();
        Isbn = isbn;
        Author = author;
        Title = title;
        Publisher = publisher;
        PublicationYear = publicationYear;
        AcquisitionDate  = DateOnly.FromDateTime(DateTime.Now);
    }
    public Book(){}
        
    //Methods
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