using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Persistence;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Repositories.Implementations;

public class MemberRepository : IMemberRepository
{
    /**** PROPERTIES ****/
    private List<Member> Members { get; } = [];
    private JsonFileManager FileManager { get; } = new JsonFileManager();
    
    /**** METHODS ****/
    public Member GetById(string memberId)
    {
        throw new NotImplementedException();
    }

    public Member GetByDni(string dni)
    {
        throw new NotImplementedException();
    }

    public List<Member> GetAll()
    {
        throw new NotImplementedException();
    }

    public void Add(Member member)
    {
        throw new NotImplementedException();
    }

    public Member Update(string memberId, MemberUpdateDto memberDto)
    {
        throw new NotImplementedException();
    }

    public bool Exists(string memberId)
    {
        throw new NotImplementedException();
    }

    public bool ExistsByDni(string dni)
    {
        throw new NotImplementedException();
    }
}