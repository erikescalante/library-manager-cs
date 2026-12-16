using LibraryManagerCs.Domain.Enums;

namespace LibraryManagerCs.Domain.Entities;

public class ReaderMember : Member
{
    // Constructors
    public ReaderMember(string dni, string firstName, string lastName, string phoneNumber, string address) 
        : base(dni, firstName, lastName, phoneNumber, address)
    { }
    public ReaderMember() {}
    
    //Methods
    public override bool CanRequestLoan(LoanType type) => true;
}