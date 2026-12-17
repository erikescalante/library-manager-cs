using LibraryManagerCs.Domain.Enums;

namespace LibraryManagerCs.Domain.Entities;

public class ReaderMember : Member
{
    /**** CONSTRUCTORS ****/
    
    // ! Constructor to create a new member
    public ReaderMember(string dni, string firstName, string lastName, string phoneNumber, string address) 
        : base(dni, firstName, lastName, phoneNumber, address)
    { }
    
    // ! Constructor to 'rehydrate' from persistence (JSON file)
    internal ReaderMember(string id, string dni, string firstName, string lastName, string phoneNumber, string address, DateOnly registrationDate, bool isActive) : base(id, dni, firstName, lastName, phoneNumber, address, registrationDate, isActive){}
    
    /**** METHODS ****/
    public override bool CanRequestLoan(LoanType type) => true;
}