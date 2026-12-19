namespace LibraryManagerCs.Domain.DTOs;

public record BookUpdateDto(
    string Isbn, 
    string Author, 
    string Genre, 
    string Title, 
    string Publisher, 
    int PublicationYear
    );