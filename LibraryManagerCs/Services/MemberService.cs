using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Repositories.Implementations;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Services;

public class MemberService(IMemberRepository memberRepository, ILoanRepository loanRepository)
{
    /**** PROPERTIES ****/
    private IMemberRepository MemberRepository { get; } = memberRepository;
    private ILoanRepository LoanRepository { get; } = loanRepository;
    
    /**** METHODS ****/
    public Member RegisterMember(Member member)
    {
        throw new NotImplementedException();
    }
    
    public Member UpdateMember(string memberId, MemberUpdateDto memberDto)
    {
        throw new NotImplementedException();
    }
    
    public void DeactivateMember(string memberId)
    {
        throw new NotImplementedException();
    }
    
    public void ReactivateMember(string memberId)
    {
        throw new NotImplementedException();
    }
    
    public Member GetMemberById(string memberId)
    {
        throw new NotImplementedException();
    }
    
    public Member GetMemberByDni(string dni)
    {
        throw new NotImplementedException();
    }
    
    public List<Member> SearchMembers(string term)
    {
        throw new NotImplementedException();
    }
    
    public List<Member> GetAllMembers()
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetLoanHistory(string memberId)
    {
        throw new NotImplementedException();
    }
}