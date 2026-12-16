using System.Text.Json.Serialization;
using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Enums;
using LibraryManagerCs.Domain.Helpers;

namespace LibraryManagerCs.Domain.Entities;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(ReaderMember), "reader")]
[JsonDerivedType(typeof(RoomReader), "room")]
public abstract class Member
{
    // Properties
    public string Id { get; private set; } 
    public string Dni { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string PhoneNumber { get; private set; }
    public string Address { get; private set; }
    public DateOnly RegistrationDate { get; private set; }
    public bool IsActive { get; private set; }
    
    // Constructors
    protected Member(string dni, string firstName, string lastName, string phoneNumber, string address)
    {
        Id = Utils.GenerateId();
        Dni = dni;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Address = address;
        RegistrationDate = DateOnly.FromDateTime(DateTime.Now);
        IsActive = true;
    }

    protected Member(string id, string dni, string firstName, string lastName, string phoneNumber, string address, DateOnly registrationDate, bool isActive)
    {
        Id = id;
        Dni = dni;
        FirstName = firstName;
        LastName = lastName;
        PhoneNumber = phoneNumber;
        Address = address;
        RegistrationDate = registrationDate;
        IsActive = isActive;
    }
    
    // Methods
    public abstract bool CanRequestLoan(LoanType type);
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

    public void UpdateInformation(MemberUpdateDto memberDto)
    {
        Dni = memberDto.Dni;
        FirstName = memberDto.FirstName;
        LastName = memberDto.LastName;
        PhoneNumber = memberDto.PhoneNumber;
        Address = memberDto.Address;
    }
    
}