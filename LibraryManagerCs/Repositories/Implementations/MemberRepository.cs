using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Persistence;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Repositories.Implementations;

public class MemberRepository : IMemberRepository
{
    /**** PROPERTIES ****/
    private readonly JsonFileManager _fileManager;
    private readonly string _filePath;
    private readonly List<Member> _members; 
    
    /**** PRIVATE DTO FOR JSON ****/
    private record MemberStorageDto(
        string MemberType,
        string Id,
        string Dni,
        string FirstName,
        string LastName,
        string PhoneNumber,
        string Address,
        DateOnly RegistrationDate,
        bool IsActive
    );
    
    /**** CONSTRUCTOR ****/
    public MemberRepository(JsonFileManager fileManager, string filePath)
    {
        _fileManager = fileManager;
        _filePath = filePath;
        _members = Load();
    }
    
    /**** METHODS ****/
    private List<Member> Load()
    {
        List<MemberStorageDto> dtos = _fileManager.ReadFile<MemberStorageDto>(_filePath);
        return dtos.Select(ToDomain).ToList();
    }

    private void SaveChanges()
    {
        List<MemberStorageDto> dtos = _members.Select(ToStorageDto).ToList();
        _fileManager.WriteFile(_filePath, dtos);
    }
    
    private static MemberStorageDto ToStorageDto(Member m) => new(
        m switch
        {
            ReaderMember => nameof(ReaderMember),
            RoomReader => nameof(RoomReader),
            _ => throw new InvalidOperationException($"Member type not suported: {m.GetType().Name}")
        },
        m.Id, m.Dni, m.FirstName, m.LastName,
        m.PhoneNumber, m.Address, m.RegistrationDate, m.IsActive
    );

    private static Member ToDomain(MemberStorageDto dto) => dto.MemberType switch
    {
        nameof(ReaderMember) => new ReaderMember(
            dto.Id, dto.Dni, dto.FirstName, dto.LastName,
            dto.PhoneNumber, dto.Address, dto.RegistrationDate, dto.IsActive),
        nameof(RoomReader) => new RoomReader(
            dto.Id, dto.Dni, dto.FirstName, dto.LastName,
            dto.PhoneNumber, dto.Address, dto.RegistrationDate, dto.IsActive),
        _ => throw new InvalidDataException($"Unknown member type in Json: '{dto.MemberType}'")
    };
    
    public void Add(Member member)
    {
        _members.Add(member);
        SaveChanges();
    }

    public void Update(string memberId, MemberUpdateDto memberDto)
    {
        Member selectedMember = _members.FirstOrDefault(b => b.Id == memberId)
                            ?? throw new KeyNotFoundException($"No member with id '{memberId}' was found.");

        selectedMember.UpdateInformation(memberDto);
        SaveChanges();
    }

    public bool Exists(string memberId) => _members.Exists(m => m.Id == memberId);

    public bool ExistsByDni(string dni) => _members.Exists(m => m.Dni == dni);

    public Member? GetById(string memberId) => _members.FirstOrDefault(m => m.Id == memberId);

    public Member? GetByDni(string dni) => _members.FirstOrDefault(m => m.Dni == dni);


    public List<Member> GetAll() => [.. _members];
}