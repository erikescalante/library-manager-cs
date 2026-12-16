using System.Text.Json.Serialization;
using LibraryManagerCs.Domain.Enums;

namespace LibraryManagerCs.Domain.Entities;

public class RoomReader : Member
{
    // Constructors
    public RoomReader(string dni, string firstName, string lastName, string phoneNumber, string address) 
        : base(dni, firstName, lastName, phoneNumber, address)
    { }
    
    [JsonConstructor]
    public RoomReader(string id, string dni, string firstName, string lastName, string phoneNumber, string address, DateOnly registrationDate, bool isActive) : base(id, dni, firstName, lastName, phoneNumber, address, registrationDate, isActive){}
    //Methods
    public override bool CanRequestLoan(LoanType type) => type.Equals(LoanType.InRoom);
}