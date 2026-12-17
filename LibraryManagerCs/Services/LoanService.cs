using LibraryManagerCs.Domain.DTOs;
using LibraryManagerCs.Domain.Entities;
using LibraryManagerCs.Domain.Enums;
using LibraryManagerCs.Repositories.Implementations;
using LibraryManagerCs.Repositories.Interfaces;

namespace LibraryManagerCs.Services;

public class LoanService(IBookRepository bookRepository, IMemberRepository memberRepository, ILoanRepository loanRepository)
{
    /**** PROPERTIES ****/
    private IBookRepository BookRepository { get; } = bookRepository;
    private IMemberRepository MemberRepository { get; } = memberRepository;
    private ILoanRepository LoanRepository { get; } = loanRepository;
    
    /**** METHODS ****/
    
    
    public Loan CreateLoan(string loanId, string memberId, LoanType type)
    {
        throw new NotImplementedException();
    }

    public Loan GetLoanById(string loanId)
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetActiveLoans()
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetOverDueLoans()
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetLoansByMember(string memberId)
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetLoansByBook(string bookId)
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetLoansBetween(DateOnly firstDate, DateOnly secondDate)
    {
        throw new NotImplementedException();
    }
    
    public void RegisterReturn(string loanId)
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetReturns()
    {
        throw new NotImplementedException();
    }
    
    public List<Loan> GetLateReturns()
    {
        throw new NotImplementedException();
    }
}