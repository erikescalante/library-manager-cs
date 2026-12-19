using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;

namespace LibraryManagerCs.Repositories.Interfaces;

public interface IMemberRepository
{
    public Member? GetById(string memberId);
    public Member? GetByDni(string dni);
    public List<Member> GetAll();
    public void Add(Member member);
    public void Update(string memberId, MemberUpdateDto memberDto);
    public bool Exists(string memberId);
    public bool ExistsByDni(string dni);
}