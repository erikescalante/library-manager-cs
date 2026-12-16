using LibraryManagerCs.Domain.Enums;

namespace LibraryManagerCs.Domain.Entities;

public class RoomReader : Member
{
    // Constructors
    public RoomReader(string dni, string firstName, string lastName, string phoneNumber, string address) 
        : base(dni, firstName, lastName, phoneNumber, address)
    { }
    public RoomReader() {}
    
    //Methods
    public override bool CanRequestLoan(LoanType type) => type.Equals(LoanType.InRoom);
}