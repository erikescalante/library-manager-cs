namespace LibraryManagerCs.Domain.DTOs;

public record BookUpdateDto(string Isbn, string Title, string Author, string Publisher, int PublicationYear) { }