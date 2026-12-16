namespace LibraryManagerCs.Domain.Entities.DTOs;

public record BookUpdateDto(string Isbn, string Title, string Author, string Publisher, int PublicationYear) { }