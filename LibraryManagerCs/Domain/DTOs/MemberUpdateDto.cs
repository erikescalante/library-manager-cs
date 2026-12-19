namespace LibraryManagerCs.Domain.DTOs;

public record MemberUpdateDto(
    string Dni, 
    string FirstName, 
    string LastName, 
    string PhoneNumber, 
    string Address
    );